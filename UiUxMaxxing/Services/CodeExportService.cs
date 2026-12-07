using System.Globalization;
using System.Text;
using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

/// <summary>
/// Generates copy-pasteable HTML+CSS, React TSX, framework-agnostic TypeScript,
/// and structured AI prompts for designs and animations.
/// </summary>
public static class CodeExportService
{
    public static CodeExportBundle BuildForDesign(
        string title,
        string templateKey,
        DesignConfig rawConfig,
        FontRecord? headingFont,
        FontRecord? bodyFont,
        IReadOnlyList<AnimationRecord>? animations = null)
    {
        var c = EditorService.CloneConfig(rawConfig);
        var headingCss = !string.IsNullOrWhiteSpace(headingFont?.Family)
            ? headingFont.Family
            : $"'{c.HeadingFont.Replace("'", string.Empty)}', sans-serif";
        var bodyCss = !string.IsNullOrWhiteSpace(bodyFont?.Family)
            ? bodyFont.Family
            : $"'{c.BodyFont.Replace("'", string.Empty)}', sans-serif";

        var htmlCss = EditorService.BuildStandaloneHtml(title, templateKey, c, headingFont, bodyFont, animations);
        var reactTsx = BuildDesignReactTsx(title, templateKey, c, headingCss, bodyCss);
        var typeScript = BuildDesignTypeScript(title, templateKey, c, headingCss, bodyCss);
        var aiPrompt = BuildDesignAiPrompt(title, templateKey, c, headingFont, bodyFont, headingCss, bodyCss, htmlCss, animations);

        return new CodeExportBundle(htmlCss, reactTsx, typeScript, aiPrompt);
    }

    public static CodeExportBundle BuildForAnimation(AnimationRecord item)
    {
        var componentName = ToPascalIdentifier(item.Title, "MotionSpecimen");
        var safeTitle = EscapeTsString(item.Title);
        var safeDesc = EscapeTsString(item.Description);
        var safeCss = item.CssSnippet.Replace("</style", "<\\/style", StringComparison.OrdinalIgnoreCase);

        var htmlCss = $@"<div class=""mx-anim-stage"">
  <button type=""button"" class=""mx-anim-target"">{System.Net.WebUtility.HtmlEncode(item.Title)}</button>
</div>

<style>
{safeCss}

@media (prefers-reduced-motion: reduce) {{
  .mx-anim-target,
  .mx-anim-target * {{
    animation: none !important;
    transition: none !important;
  }}
}}
</style>";

        var triggerLine = item.TriggerType switch
        {
            "click" => "onClick={() => setActive((v) => !v)}",
            "loop" => "animate={reduced ? undefined : { scale: [1, 1.03, 1], opacity: [0.92, 1, 0.92] }} transition={{ repeat: Infinity, duration: 2.2 / speed }}",
            _ => "whileHover={reduced ? undefined : { y: -2, scale: 1.02 }} whileTap={reduced ? undefined : { scale: 0.97 }}"
        };

        var reactTsx = $@"import {{ useState }} from ""react"";
import {{ motion, useReducedMotion }} from ""motion/react"";

export interface {componentName}Props {{
  label?: string;
  speed?: number;
  className?: string;
}}

export function {componentName}({{
  label = ""{safeTitle}"",
  speed = 1,
  className = """",
}}: {componentName}Props) {{
  const reduced = useReducedMotion();
  const [active, setActive] = useState(false);

  return (
    <motion.button
      type=""button""
      className={{className}}
      {triggerLine}
      animate={{
        reduced
          ? undefined
          : active
            ? {{ scale: 0.97, y: 0 }}
            : {{ scale: 1, y: 0 }}
      }}
      transition={{{{ type: ""spring"", stiffness: 420, damping: 28, duration: 0.35 / speed }}}}
      style={{{{
        padding: ""10px 18px"",
        borderRadius: 6,
        border: ""1px solid currentColor"",
        cursor: ""pointer"",
        fontWeight: 600,
      }}}}
    >
      {{label}}
    </motion.button>
  );
}}";

        var tsTriggerSnippet = item.TriggerType switch
        {
            "click" => @"  element.addEventListener(""click"", () => {
    animate(element, { scale: [1, 0.96, 1] }, { type: ""spring"", bounce: 0.15, duration: 0.36 * scale });
  });",
            "loop" => @"  animate(
    element,
    { opacity: [0.85, 1, 0.85], y: [0, -3, 0] },
    { repeat: Infinity, duration: 2.2 * scale, ease: ""easeInOut"" }
  );",
            _ => @"  element.addEventListener(""pointerenter"", () => {
    animate(element, { y: -2, scale: 1.02 }, { type: ""spring"", bounce: 0, duration: 0.28 * scale });
  });
  element.addEventListener(""pointerleave"", () => {
    animate(element, { y: 0, scale: 1 }, { type: ""spring"", bounce: 0, duration: 0.24 * scale });
  });"
        };

        var typeScript = $@"import {{ animate }} from ""motion"";

export interface MotionOptions {{
  speed?: number;
}}

export function attach{componentName}(element: HTMLElement, options: MotionOptions = {{}}): void {{
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) {{
    return;
  }}

  const speed = options.speed && options.speed > 0 ? options.speed : 1;
  const scale = 1 / speed;
{tsTriggerSnippet}
}}

// Description: {safeDesc}";

        var aiPrompt = $@"You are a senior design engineer. Replicate the ""{item.Title}"" UI motion interaction as closely as possible.

Motion Spec:
- Platform: {(item.Platform == "app" ? "Mobile App" : "Web")}
- Category: {item.Category}
- Trigger: `{item.TriggerType}`
- Behavior: {item.Description}
- Mechanics: {DescribeMotionContract(item.DemoKey)}

Reference HTML + CSS:
```html
{htmlCss}
```

Reference TypeScript / Motion Implementation:
```ts
{BuildMotionSampleCode(item.DemoKey)}
```

Design & Engineering Principles (Follow Strictly):
- Animate only GPU-composited properties (`transform`, `opacity`, `clip-path`) — never layout properties (`width`, `height`, `top`, `left`).
- Keep interaction latency zero: respond immediately on `pointerdown` / `:active` (`scale(0.97)`) and use interruptible spring physics or `cubic-bezier(0.22, 1, 0.36, 1)`.
- Use quiet hairline borders (`color-mix(in srgb, currentColor 14%, transparent)`), visible `:focus-visible` outlines, and >= 4.5:1 contrast.
- Respect `@media (prefers-reduced-motion: reduce)` by disabling motion while keeping all interactive states functional.";

        return new CodeExportBundle(htmlCss, reactTsx, typeScript, aiPrompt);
    }

    public static CodeExportBundle BuildForDynamicMotion(DynamicMotionSpecimen specimen)
    {
        var componentName = ToPascalIdentifier(specimen.Title, "DynamicMotionSpecimen");
        var safeTitle = EscapeTsString(specimen.Title);
        var safeDesc = EscapeTsString(specimen.Description);
        var safeCss = specimen.CssSnippet.Replace("</style", "<\\/style", StringComparison.OrdinalIgnoreCase);

        var htmlMarkup = specimen.DemoKey switch
        {
            "morphing-tabs" => @"<div class=""dyn-tabs"" role=""tablist"">
  <span class=""dyn-tabs__pill"" aria-hidden=""true""></span>
  <button type=""button"" role=""tab"" aria-selected=""true"">Design</button>
  <button type=""button"" role=""tab"" aria-selected=""false"">Tokens</button>
  <button type=""button"" role=""tab"" aria-selected=""false"">Code</button>
</div>",
            "tilt-card-3d" => @"<div class=""dyn-tilt-card"">
  <strong>Specimen 03</strong>
  <p>Pointer-driven 3D perspective tilt</p>
</div>",
            "kinetic-word-reveal" => @"<p class=""dyn-words"">
  <span class=""dyn-word-mask""><span class=""dyn-word"">Fluid</span></span>
  <span class=""dyn-word-mask""><span class=""dyn-word"">Crafted</span></span>
  <span class=""dyn-word-mask""><span class=""dyn-word"">Motion</span></span>
</p>",
            "magnification-dock" => @"<div class=""dyn-dock"" role=""toolbar"" aria-label=""Quick dock"">
  <button type=""button"" class=""dyn-dock__item"">01</button>
  <button type=""button"" class=""dyn-dock__item"">02</button>
  <button type=""button"" class=""dyn-dock__item"">03</button>
  <button type=""button"" class=""dyn-dock__item"">04</button>
  <button type=""button"" class=""dyn-dock__item"">05</button>
</div>",
            "expanding-stack" => @"<div class=""dyn-stack"" data-expanded=""false"">
  <div class=""dyn-stack__card"">Token Sync Complete</div>
  <div class=""dyn-stack__card"">Export Bundle Ready</div>
  <div class=""dyn-stack__card"">Contrast AAA Verified</div>
</div>",
            "rolling-counter" => @"<div class=""dyn-counter"">
  <span class=""dyn-counter__val"">1,240</span>
  <button type=""button"">+128</button>
</div>",
            "morphing-command-pill" => @"<div class=""dyn-command-pill"" data-open=""false"">
  <button type=""button"">Ready · Expand</button>
  <button type=""button"">Copy</button>
  <button type=""button"">Export</button>
</div>",
            _ => $@"<button type=""button"" class=""dyn-magnetic-btn"">{System.Net.WebUtility.HtmlEncode(specimen.Title)}</button>"
        };

        var htmlCss = $@"{htmlMarkup}

<style>
{safeCss}

@media (prefers-reduced-motion: reduce) {{
  *,
  *::before,
  *::after {{
    animation: none !important;
    transition: none !important;
  }}
}}
</style>";

        var reactTsx = $@"import {{ useState }} from ""react"";
import {{ motion, useReducedMotion }} from ""motion/react"";

export interface {componentName}Props {{
  title?: string;
  speed?: number;
}}

export function {componentName}({{
  title = ""{safeTitle}"",
  speed = 1,
}}: {componentName}Props) {{
  const reduced = useReducedMotion();
  const [active, setActive] = useState(false);

  return (
    <motion.div
      initial={{ reduced ? false : {{ opacity: 0, y: 10 }} }}
      animate={{ reduced ? undefined : {{ opacity: 1, y: active ? -4 : 0, scale: active ? 1.02 : 1 }} }}
      whileHover={{ reduced ? undefined : {{ y: -2 }} }}
      whileTap={{ reduced ? undefined : {{ scale: 0.97 }} }}
      transition={{{{ type: ""spring"", bounce: 0.15, duration: 0.38 / speed }}}}
      onClick={{() => setActive((prev) => !prev)}}
      style={{{{
        display: ""inline-flex"",
        alignItems: ""center"",
        gap: 10,
        padding: ""10px 16px"",
        borderRadius: 8,
        border: ""1px solid rgba(24, 23, 21, 0.16)"",
        cursor: ""pointer"",
      }}}}
    >
      <span>{{title}}</span>
    </motion.div>
  );
}}";

        var typeScript = $@"import {{ animate }} from ""motion"";

export interface DynamicMotionOptions {{
  speed?: number;
}}

export function mount{componentName}(root: HTMLElement, options: DynamicMotionOptions = {{}}): () => void {{
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) {{
    return () => {{}};
  }}

  const scale = options.speed && options.speed > 0 ? 1 / options.speed : 1;
  const onEnter = () => {{
    animate(root, {{ y: -3, scale: 1.02 }}, {{ type: ""spring"", bounce: 0.18, duration: 0.34 * scale }});
  }};
  const onLeave = () => {{
    animate(root, {{ y: 0, scale: 1 }}, {{ type: ""spring"", bounce: 0.1, duration: 0.28 * scale }});
  }};

  root.addEventListener(""pointerenter"", onEnter);
  root.addEventListener(""pointerleave"", onLeave);

  return () => {{
    root.removeEventListener(""pointerenter"", onEnter);
    root.removeEventListener(""pointerleave"", onLeave);
  }};
}}

// {safeDesc}";

        var aiPrompt = $@"You are a senior design engineer. Replicate the ""{specimen.Title}"" interactive UI motion component (`{specimen.DemoKey}`) near-exact.

Motion Spec:
- Platform: {(specimen.Platform == "app" ? "Mobile App" : "Web")}
- Category: {specimen.Category}
- Trigger: `{specimen.TriggerType}`
- Behavior: {specimen.Description}
- Mechanics: {DescribeMotionContract(specimen.DemoKey)}

Reference HTML + CSS Structure:
```html
{htmlCss}
```

Reference TypeScript / Motion Implementation (replicate this exact interaction & physics):
```ts
{BuildMotionSampleCode(specimen.DemoKey)}
```

Design & Motion Craft Principles (Follow Strictly):
- Interruptible spring physics: critically damped by default, subtle bounce only on pointer release or click settle.
- GPU-composited transforms only (`transform`, `opacity`, `clip-path`); instant tactile `:active` / `pointerdown` feedback (`scale(0.97)`).
- Maintain clean visual hierarchy, quiet hairline borders, keyboard accessibility (`role`, `aria-selected`/`aria-expanded`, `:focus-visible`), and >= 4.5:1 contrast.
- Respect `@media (prefers-reduced-motion: reduce)` while keeping every click/tab/toggle state fully functional.";

        return new CodeExportBundle(htmlCss, reactTsx, typeScript, aiPrompt);
    }

    private static string BuildDesignReactTsx(
        string title,
        string templateKey,
        DesignConfig c,
        string headingCss,
        string bodyCss)
    {
        var componentName = ToPascalIdentifier(
            string.IsNullOrWhiteSpace(title) ? c.BrandName : title,
            "UiDesignSpecimen");
        var isMobile = templateKey.StartsWith("mobile-", StringComparison.OrdinalIgnoreCase);
        var accentInk = GetAccentInk(c.AccentHex);

        if (c.Blocks.Count > 0)
        {
            return BuildBlocksReactTsx(componentName, isMobile, c, headingCss, bodyCss, accentInk);
        }

        var bodyJsx = templateKey switch
        {
            "analytics-ledger" => @"      <div style={{ display: ""grid"", gridTemplateColumns: ""repeat(auto-fit, minmax(160px, 1fr))"", gap: 12 }}>
        <div style={cardStyle}><div style={mutedStyle}>Revenue</div><div style={numStyle}>$48,920</div></div>
        <div style={cardStyle}><div style={mutedStyle}>Payouts</div><div style={numStyle}>1,420</div></div>
        <div style={cardStyle}><div style={mutedStyle}>Retention</div><div style={numStyle}>98.4%</div></div>
      </div>",
            "tiered-pricing" => @"      <div style={{ display: ""grid"", gridTemplateColumns: ""repeat(auto-fit, minmax(170px, 1fr))"", gap: 12 }}>
        <div style={cardStyle}><div style={mutedStyle}>Solo</div><div style={numStyle}>$0</div></div>
        <div style={{ ...cardStyle, background: ""var(--ui-primary)"", color: ""var(--ui-bg)"" }}>
          <div>Studio</div>
          <div style={numStyle}>$19</div>
          <a href=""#"" style={{ ...accentBtnStyle, marginTop: 12 }}>{primaryCta}</a>
        </div>
        <div style={cardStyle}><div style={mutedStyle}>Agency</div><div style={numStyle}>$49</div></div>
      </div>",
            "mobile-wallet" => @"      <div style={{ ...cardStyle, background: ""var(--ui-primary)"", color: ""var(--ui-bg)"" }}>
        <div style={{ fontSize: 13, opacity: 0.78 }}>Available balance</div>
        <div style={numStyle}>$12,480.50</div>
        <a href=""#"" style={{ ...accentBtnStyle, marginTop: 14 }}>{primaryCta}</a>
      </div>",
            "kanban-sprint" => @"      <div style={{ display: ""grid"", gridTemplateColumns: ""repeat(auto-fit, minmax(160px, 1fr))"", gap: 12 }}>
        <div style={cardStyle}><div style={mutedStyle}>To do</div><p style={{ margin: ""8px 0 0"" }}>Token audit &amp; type scale</p></div>
        <div style={cardStyle}><div style={mutedStyle}>In progress</div><p style={{ margin: ""8px 0 0"" }}>Export flow QA</p></div>
        <div style={cardStyle}><div style={mutedStyle}>Done</div><p style={{ margin: ""8px 0 0"" }}>RLS security rules</p></div>
      </div>",
            _ => @"      <div style={{ display: ""flex"", flexWrap: ""wrap"", gap: 10 }}>
        <a href=""#"" style={primaryBtnStyle}>{primaryCta}</a>
        <a href=""#"" style={secondaryBtnStyle}>{secondaryCta}</a>
      </div>"
        };

        return $@"import type {{ CSSProperties }} from ""react"";

export interface {componentName}Props {{
  brandName?: string;
  headline?: string;
  subheadline?: string;
  primaryCta?: string;
  secondaryCta?: string;
}}

export function {componentName}({{
  brandName = ""{EscapeTsString(string.IsNullOrWhiteSpace(c.BrandName) ? "Studio Specimen" : c.BrandName)}"",
  headline = ""{EscapeTsString(string.IsNullOrWhiteSpace(c.Headline) ? "Interface Architecture" : c.Headline)}"",
  subheadline = ""{EscapeTsString(c.Subheadline)}"",
  primaryCta = ""{EscapeTsString(string.IsNullOrWhiteSpace(c.PrimaryCta) ? "Get started" : c.PrimaryCta)}"",
  secondaryCta = ""{EscapeTsString(string.IsNullOrWhiteSpace(c.SecondaryCta) ? "Learn more" : c.SecondaryCta)}"",
}}: {componentName}Props) {{
  const themeVars = {{
    ""--ui-bg"": ""{c.BgHex}"",
    ""--ui-surface"": ""{c.SurfaceHex}"",
    ""--ui-primary"": ""{c.PrimaryHex}"",
    ""--ui-accent"": ""{c.AccentHex}"",
    ""--ui-text"": ""{c.TextHex}"",
    ""--ui-muted"": ""{c.MutedHex}"",
    ""--ui-radius"": ""{c.RadiusPx}px"",
    ""--ui-font-display"": ""{EscapeTsString(headingCss)}"",
    ""--ui-font-body"": ""{EscapeTsString(bodyCss)}"",
  }} as CSSProperties;

  const cardStyle: CSSProperties = {{
    background: ""var(--ui-surface)"",
    padding: 18,
    borderRadius: ""var(--ui-radius)"",
  }};
  const mutedStyle: CSSProperties = {{ color: ""var(--ui-muted)"", fontSize: 13 }};
  const numStyle: CSSProperties = {{ fontSize: 24, fontWeight: 700, fontVariantNumeric: ""tabular-nums"", marginTop: 6 }};
  const primaryBtnStyle: CSSProperties = {{
    display: ""inline-block"",
    background: ""var(--ui-primary)"",
    color: ""var(--ui-bg)"",
    textDecoration: ""none"",
    fontWeight: 600,
    padding: ""12px 20px"",
    borderRadius: ""var(--ui-radius)"",
  }};
  const secondaryBtnStyle: CSSProperties = {{
    display: ""inline-block"",
    background: ""var(--ui-surface)"",
    color: ""var(--ui-text)"",
    textDecoration: ""none"",
    fontWeight: 600,
    padding: ""12px 18px"",
    borderRadius: ""var(--ui-radius)"",
  }};
  const accentBtnStyle: CSSProperties = {{
    display: ""inline-block"",
    background: ""var(--ui-accent)"",
    color: ""{accentInk}"",
    textDecoration: ""none"",
    fontWeight: 700,
    padding: ""10px 18px"",
    borderRadius: ""var(--ui-radius)"",
  }};

  return (
    <section
      data-theme=""{c.ThemeMode}""
      data-motion=""{c.AnimationKey}""
      style={{{{
        ...themeVars,
        maxWidth: {(isMobile ? 390 : 920)},
        margin: ""0 auto"",
        padding: 28,
        background: ""var(--ui-bg)"",
        color: ""var(--ui-text)"",
        fontFamily: ""var(--ui-font-body)"",
        borderRadius: ""calc(var(--ui-radius) + 6px)"",
        border: ""1px solid rgba(127, 127, 127, 0.2)"",
      }}}}
    >
      <header
        style={{{{
          display: ""flex"",
          justifyContent: ""space-between"",
          alignItems: ""center"",
          paddingBottom: 14,
          marginBottom: 24,
          borderBottom: ""1px solid rgba(127, 127, 127, 0.18)"",
          fontSize: 14,
          fontWeight: 600,
        }}}}
      >
        <span style={{{{ display: ""inline-flex"", alignItems: ""center"", gap: 8 }}}}>
          <span style={{{{ width: 10, height: 10, borderRadius: 999, background: ""var(--ui-accent)"" }}}} />
          {{brandName}}
        </span>
        <span style={{mutedStyle}}>{EscapeTsString(c.HeadingFont)}</span>
      </header>

      <h1
        style={{{{
          fontFamily: ""var(--ui-font-display)"",
          fontSize: ""clamp(1.85rem, 4.5vw, 3.25rem)"",
          lineHeight: 1.02,
          letterSpacing: ""-0.03em"",
          margin: ""0 0 12px"",
        }}}}
      >
        {{headline}}
      </h1>

      {{subheadline && (
        <p style={{{{ fontSize: 17, lineHeight: 1.5, color: ""var(--ui-muted)"", margin: ""0 0 24px"", maxWidth: ""54ch"" }}}}>
          {{subheadline}}
        </p>
      )}}

{bodyJsx}
    </section>
  );
}}";
    }

    private static string BuildBlocksReactTsx(
        string componentName,
        bool isMobile,
        DesignConfig c,
        string headingCss,
        string bodyCss,
        string accentInk)
    {
        var blocksArray = new StringBuilder();
        blocksArray.AppendLine("  const defaultBlocks: PageBlockSpec[] = [");
        foreach (var b in c.Blocks)
        {
            blocksArray.AppendLine("    {");
            blocksArray.AppendLine($"      id: \"{EscapeTsString(b.Id)}\",");
            blocksArray.AppendLine($"      type: \"{EscapeTsString(b.Type)}\",");
            blocksArray.AppendLine($"      variant: \"{EscapeTsString(b.Variant)}\",");
            blocksArray.AppendLine($"      eyebrow: \"{EscapeTsString(b.Eyebrow)}\",");
            blocksArray.AppendLine($"      heading: \"{EscapeTsString(b.Heading)}\",");
            blocksArray.AppendLine($"      body: \"{EscapeTsString(b.Body)}\",");
            blocksArray.AppendLine($"      primaryCta: \"{EscapeTsString(b.PrimaryCta)}\",");
            blocksArray.AppendLine($"      secondaryCta: \"{EscapeTsString(b.SecondaryCta)}\",");
            blocksArray.AppendLine($"      animationKey: \"{EscapeTsString(b.AnimationKey)}\",");
            blocksArray.AppendLine($"      headingAnimationKey: \"{EscapeTsString(b.HeadingAnimationKey)}\",");
            blocksArray.AppendLine($"      ctaAnimationKey: \"{EscapeTsString(b.CtaAnimationKey)}\",");
            blocksArray.Append("      items: [");
            foreach (var it in b.Items)
            {
                blocksArray.Append($"{{ title: \"{EscapeTsString(it.Title)}\", value: \"{EscapeTsString(it.Value)}\", subtitle: \"{EscapeTsString(it.Subtitle)}\", animationKey: \"{EscapeTsString(it.AnimationKey)}\" }}, ");
            }
            blocksArray.AppendLine("],");
            blocksArray.AppendLine("    },");
        }
        blocksArray.AppendLine("  ];");

        return $@"import type {{ CSSProperties }} from ""react"";
import {{ motion, useReducedMotion }} from ""motion/react"";

export interface PageBlockItem {{
  title: string;
  value?: string;
  subtitle?: string;
  animationKey?: string;
}}

export interface PageBlockSpec {{
  id: string;
  type: string;
  variant?: string;
  eyebrow?: string;
  heading: string;
  body?: string;
  primaryCta?: string;
  secondaryCta?: string;
  animationKey?: string;
  headingAnimationKey?: string;
  ctaAnimationKey?: string;
  items?: PageBlockItem[];
}}

export interface {componentName}Props {{
  blocks?: PageBlockSpec[];
}}

function motionPropsFor(key: string | undefined, reduced: boolean | null) {{
  if (reduced || !key || key === ""none"") return {{}};
  if (key.includes(""shutter"")) return {{ initial: {{ opacity: 0.35, clipPath: ""inset(0 0 100% 0)"" }}, animate: {{ opacity: 1, clipPath: ""inset(0 0 0% 0)"" }}, transition: {{ duration: 0.52 }} }};
  if (key.includes(""spring"") || key.includes(""tilt"")) return {{ whileHover: {{ y: -4, scale: 1.02 }}, transition: {{ type: ""spring"" as const, bounce: 0.2, duration: 0.36 }} }};
  if (key.includes(""magnetic"") || key.includes(""press"")) return {{ whileHover: {{ y: -2, scale: 1.02 }}, whileTap: {{ scale: 0.97 }}, transition: {{ type: ""spring"" as const, bounce: 0.2, duration: 0.3 }} }};
  return {{ initial: {{ opacity: 0, y: 12 }}, animate: {{ opacity: 1, y: 0 }}, transition: {{ duration: 0.4 }} }};
}}

export function {componentName}({{ blocks }}: {componentName}Props) {{
  const reduced = useReducedMotion();
{blocksArray}
  const activeBlocks = blocks ?? defaultBlocks;
  const themeVars = {{
    ""--ui-bg"": ""{c.BgHex}"",
    ""--ui-surface"": ""{c.SurfaceHex}"",
    ""--ui-primary"": ""{c.PrimaryHex}"",
    ""--ui-accent"": ""{c.AccentHex}"",
    ""--ui-text"": ""{c.TextHex}"",
    ""--ui-muted"": ""{c.MutedHex}"",
    ""--ui-radius"": ""{c.RadiusPx}px"",
    ""--ui-font-display"": ""{EscapeTsString(headingCss)}"",
    ""--ui-font-body"": ""{EscapeTsString(bodyCss)}"",
  }} as CSSProperties;

  return (
    <main
      data-theme=""{c.ThemeMode}""
      data-motion=""{c.AnimationKey}""
      style={{{{
        ...themeVars,
        maxWidth: {(isMobile ? 390 : 960)},
        margin: ""0 auto"",
        padding: 28,
        background: ""var(--ui-bg)"",
        color: ""var(--ui-text)"",
        fontFamily: ""var(--ui-font-body)"",
        borderRadius: ""calc(var(--ui-radius) + 6px)"",
        display: ""flex"",
        flexDirection: ""column"",
        gap: 24,
      }}}}
    >
      {{activeBlocks.map((block) => {{
        const sectionAnim = block.animationKey && block.animationKey !== ""none"" ? block.animationKey : ""{c.AnimationKey}"";
        return (
        <motion.section
          key={{block.id}}
          data-motion={{sectionAnim}}
          {{...motionPropsFor(sectionAnim, reduced)}}
          style={{{{
            padding: block.type === ""cta"" ? 20 : 0,
            borderRadius: ""var(--ui-radius)"",
            background: block.type === ""cta"" && block.variant === ""accent"" ? ""var(--ui-primary)"" : undefined,
            color: block.type === ""cta"" && block.variant === ""accent"" ? ""var(--ui-bg)"" : undefined,
            textAlign: block.variant === ""centered"" ? ""center"" : ""left"",
          }}}}
        >
          {{block.eyebrow && (
            <div style={{{{ color: ""var(--ui-accent)"", fontSize: 12, fontWeight: 700, textTransform: ""uppercase"" }}}}>
              {{block.eyebrow}}
            </div>
          )}}
          <motion.h2
            data-motion={{block.headingAnimationKey}}
            {{...motionPropsFor(block.headingAnimationKey, reduced)}}
            style={{{{ fontFamily: ""var(--ui-font-display)"", margin: ""4px 0 8px"" }}}}
          >
            {{block.heading}}
          </motion.h2>
          {{block.body && <p style={{{{ margin: ""0 0 12px"", opacity: 0.85 }}}}>{{block.body}}</p>}}
          {{block.items && block.items.length > 0 && (
            <div style={{{{ display: ""grid"", gridTemplateColumns: ""repeat(auto-fit, minmax(170px, 1fr))"", gap: 12 }}}}>
              {{block.items.map((it, idx) => (
                <motion.div
                  key={{idx}}
                  data-motion={{it.animationKey}}
                  {{...motionPropsFor(it.animationKey, reduced)}}
                  style={{{{ background: ""var(--ui-surface)"", color: ""var(--ui-text)"", padding: 14, borderRadius: ""var(--ui-radius)"" }}}}
                >
                  <div style={{{{ fontWeight: 600 }}}}>{{it.title}}</div>
                  {{it.value && <div style={{{{ fontSize: 22, fontWeight: 700, marginTop: 4 }}}}>{{it.value}}</div>}}
                  {{it.subtitle && <div style={{{{ fontSize: 13, color: ""var(--ui-muted)"", marginTop: 4 }}}}>{{it.subtitle}}</div>}}
                </motion.div>
              ))}}
            </div>
          )}}
          {{(block.primaryCta || block.secondaryCta) && (
            <div style={{{{ display: ""flex"", flexWrap: ""wrap"", gap: 10, marginTop: 12, justifyContent: block.variant === ""centered"" ? ""center"" : ""flex-start"" }}}}>
              {{block.primaryCta && (
                <motion.a
                  href=""#""
                  data-motion={{block.ctaAnimationKey}}
                  {{...motionPropsFor(block.ctaAnimationKey, reduced)}}
                  style={{{{
                    display: ""inline-block"",
                    padding: ""10px 18px"",
                    borderRadius: ""var(--ui-radius)"",
                    background: ""var(--ui-accent)"",
                    color: ""{accentInk}"",
                    fontWeight: 700,
                    textDecoration: ""none"",
                  }}}}
                >
                  {{block.primaryCta}}
                </motion.a>
              )}}
              {{block.secondaryCta && (
                <motion.a
                  href=""#""
                  data-motion={{block.ctaAnimationKey}}
                  {{...motionPropsFor(block.ctaAnimationKey, reduced)}}
                  style={{{{
                    display: ""inline-block"",
                    padding: ""10px 18px"",
                    borderRadius: ""var(--ui-radius)"",
                    background: ""var(--ui-surface)"",
                    color: ""var(--ui-text)"",
                    fontWeight: 600,
                    textDecoration: ""none"",
                  }}}}
                >
                  {{block.secondaryCta}}
                </motion.a>
              )}}
            </div>
          )}}
        </motion.section>
        );
      }})}}
    </main>
  );
}}";
    }

    private static string BuildDesignTypeScript(
        string title,
        string templateKey,
        DesignConfig c,
        string headingCss,
        string bodyCss)
    {
        var isMobile = templateKey.StartsWith("mobile-", StringComparison.OrdinalIgnoreCase);

        if (c.Blocks.Count > 0)
        {
            var blocksTs = new StringBuilder();
            blocksTs.AppendLine("[");
            foreach (var b in c.Blocks)
            {
                blocksTs.Append($"    {{ id: \"{EscapeTsString(b.Id)}\", type: \"{EscapeTsString(b.Type)}\", variant: \"{EscapeTsString(b.Variant)}\", eyebrow: \"{EscapeTsString(b.Eyebrow)}\", heading: \"{EscapeTsString(b.Heading)}\", body: \"{EscapeTsString(b.Body)}\", primaryCta: \"{EscapeTsString(b.PrimaryCta)}\", secondaryCta: \"{EscapeTsString(b.SecondaryCta)}\", animationKey: \"{EscapeTsString(b.AnimationKey)}\", headingAnimationKey: \"{EscapeTsString(b.HeadingAnimationKey)}\", ctaAnimationKey: \"{EscapeTsString(b.CtaAnimationKey)}\", items: [");
                foreach (var it in b.Items)
                {
                    blocksTs.Append($"{{ title: \"{EscapeTsString(it.Title)}\", value: \"{EscapeTsString(it.Value)}\", subtitle: \"{EscapeTsString(it.Subtitle)}\", animationKey: \"{EscapeTsString(it.AnimationKey)}\" }}, ");
                }
                blocksTs.AppendLine("] },");
            }
            blocksTs.Append("  ]");

            return $@"import {{ animate }} from ""motion"";

export interface EditorBlockItemSpec {{
  title: string;
  value?: string;
  subtitle?: string;
  animationKey?: string;
}}

export interface EditorBlockSpec {{
  id: string;
  type: string;
  variant: string;
  eyebrow: string;
  heading: string;
  body: string;
  primaryCta: string;
  secondaryCta: string;
  animationKey: string;
  headingAnimationKey: string;
  ctaAnimationKey: string;
  items: EditorBlockItemSpec[];
}}

export interface ComposedPageConfig {{
  bgHex: string;
  surfaceHex: string;
  primaryHex: string;
  accentHex: string;
  textHex: string;
  mutedHex: string;
  radiusPx: number;
  headingFontCss: string;
  bodyFontCss: string;
  animationKey: string;
  blocks: EditorBlockSpec[];
}}

export const defaultPageConfig: ComposedPageConfig = {{
  bgHex: ""{c.BgHex}"",
  surfaceHex: ""{c.SurfaceHex}"",
  primaryHex: ""{c.PrimaryHex}"",
  accentHex: ""{c.AccentHex}"",
  textHex: ""{c.TextHex}"",
  mutedHex: ""{c.MutedHex}"",
  radiusPx: {c.RadiusPx.ToString(CultureInfo.InvariantCulture)},
  headingFontCss: ""{EscapeTsString(headingCss)}"",
  bodyFontCss: ""{EscapeTsString(bodyCss)}"",
  animationKey: ""{c.AnimationKey}"",
  blocks: {blocksTs},
}};

export function attachLibraryMotion(root: HTMLElement): void {{
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  root.querySelectorAll<HTMLElement>(""[data-motion]"").forEach((el, idx) => {{
    const key = el.dataset.motion || ""none"";
    if (key === ""none"") return;
    if (key.includes(""shutter"")) {{
      animate(el, {{ clipPath: [""inset(0 0 100% 0)"", ""inset(0 0 0% 0)""], opacity: [0.35, 1] }}, {{ duration: 0.52, delay: idx * 0.04 }});
    }} else if (key.includes(""spring"") || key.includes(""magnetic"") || key.includes(""tilt"")) {{
      el.addEventListener(""pointerenter"", () => animate(el, {{ y: -3, scale: 1.02 }}, {{ type: ""spring"", bounce: 0.2, duration: 0.3 }}));
      el.addEventListener(""pointerleave"", () => animate(el, {{ y: 0, scale: 1 }}, {{ type: ""spring"", bounce: 0.12, duration: 0.28 }}));
    }} else {{
      animate(el, {{ y: [12, 0], opacity: [0.25, 1] }}, {{ duration: 0.42, delay: idx * 0.04 }});
    }}
  }});
}}

export function mountComposedPage(container: HTMLElement, cfg: ComposedPageConfig = defaultPageConfig): HTMLElement {{
  const main = document.createElement(""main"");
  main.style.maxWidth = ""{(isMobile ? "390px" : "960px")}"";
  main.style.margin = ""0 auto"";
  main.style.padding = ""28px"";
  main.style.background = cfg.bgHex;
  main.style.color = cfg.textHex;
  main.style.fontFamily = cfg.bodyFontCss;
  main.style.display = ""flex"";
  main.style.flexDirection = ""column"";
  main.style.gap = ""22px"";

  for (const block of cfg.blocks) {{
    const section = document.createElement(""section"");
    const motionKey = block.animationKey && block.animationKey !== ""none"" ? block.animationKey : cfg.animationKey;
    if (motionKey && motionKey !== ""none"") section.dataset.motion = motionKey;
    if (block.variant === ""centered"") section.style.textAlign = ""center"";

    if (block.eyebrow) {{
      const eb = document.createElement(""p"");
      eb.textContent = block.eyebrow;
      eb.style.fontSize = ""12px"";
      eb.style.fontWeight = ""700"";
      eb.style.textTransform = ""uppercase"";
      eb.style.margin = ""0 0 6px"";
      section.appendChild(eb);
    }}

    const h = document.createElement(""h2"");
    h.textContent = block.heading;
    if (block.headingAnimationKey && block.headingAnimationKey !== ""none"") h.dataset.motion = block.headingAnimationKey;
    h.style.fontFamily = cfg.headingFontCss;
    h.style.margin = ""0 0 8px"";
    section.appendChild(h);

    if (block.body) {{
      const p = document.createElement(""p"");
      p.textContent = block.body;
      p.style.color = cfg.mutedHex;
      section.appendChild(p);
    }}

    if (block.items.length > 0) {{
      const grid = document.createElement(""div"");
      grid.style.display = ""grid"";
      grid.style.gridTemplateColumns = ""repeat(auto-fit, minmax(170px, 1fr))"";
      grid.style.gap = ""12px"";
      for (const item of block.items) {{
        const card = document.createElement(""div"");
        if (item.animationKey && item.animationKey !== ""none"") card.dataset.motion = item.animationKey;
        card.style.background = cfg.surfaceHex;
        card.style.padding = ""14px"";
        card.style.borderRadius = `${{cfg.radiusPx}}px`;
        const t = document.createElement(""div"");
        t.textContent = item.title;
        card.appendChild(t);
        if (item.value) {{
          const v = document.createElement(""strong"");
          v.textContent = item.value;
          card.appendChild(v);
        }}
        if (item.subtitle) {{
          const s = document.createElement(""p"");
          s.textContent = item.subtitle;
          s.style.color = cfg.mutedHex;
          s.style.margin = ""4px 0 0"";
          card.appendChild(s);
        }}
        grid.appendChild(card);
      }}
      section.appendChild(grid);
    }}

    if (block.primaryCta || block.secondaryCta) {{
      const actions = document.createElement(""div"");
      actions.style.display = ""flex"";
      actions.style.flexWrap = ""wrap"";
      actions.style.gap = ""10px"";
      actions.style.marginTop = ""12px"";
      if (block.primaryCta) {{
        const a1 = document.createElement(""a"");
        a1.href = ""#"";
        a1.textContent = block.primaryCta;
        if (block.ctaAnimationKey && block.ctaAnimationKey !== ""none"") a1.dataset.motion = block.ctaAnimationKey;
        a1.style.background = cfg.primaryHex;
        a1.style.color = cfg.bgHex;
        a1.style.padding = ""10px 18px"";
        a1.style.borderRadius = `${{cfg.radiusPx}}px`;
        a1.style.textDecoration = ""none"";
        actions.appendChild(a1);
      }}
      if (block.secondaryCta) {{
        const a2 = document.createElement(""a"");
        a2.href = ""#"";
        a2.textContent = block.secondaryCta;
        if (block.ctaAnimationKey && block.ctaAnimationKey !== ""none"") a2.dataset.motion = block.ctaAnimationKey;
        a2.style.background = cfg.surfaceHex;
        a2.style.color = cfg.textHex;
        a2.style.padding = ""10px 18px"";
        a2.style.borderRadius = `${{cfg.radiusPx}}px`;
        a2.style.textDecoration = ""none"";
        actions.appendChild(a2);
      }}
      section.appendChild(actions);
    }}
    main.appendChild(section);
  }}

  container.replaceChildren(main);
  attachLibraryMotion(main);
  return main;
}}

// Source page: {EscapeTsString(title)}";
        }

        return $@"export interface DesignThemeConfig {{
  templateKey: string;
  brandName: string;
  headline: string;
  subheadline: string;
  primaryCta: string;
  secondaryCta: string;
  headingFontCss: string;
  bodyFontCss: string;
  bgHex: string;
  surfaceHex: string;
  primaryHex: string;
  accentHex: string;
  textHex: string;
  mutedHex: string;
  radiusPx: number;
  themeMode: ""light"" | ""dark"";
  animationKey: string;
}}

export const defaultConfig: DesignThemeConfig = {{
  templateKey: ""{EscapeTsString(templateKey)}"",
  brandName: ""{EscapeTsString(string.IsNullOrWhiteSpace(c.BrandName) ? "Studio Specimen" : c.BrandName)}"",
  headline: ""{EscapeTsString(string.IsNullOrWhiteSpace(c.Headline) ? "Interface Architecture" : c.Headline)}"",
  subheadline: ""{EscapeTsString(c.Subheadline)}"",
  primaryCta: ""{EscapeTsString(string.IsNullOrWhiteSpace(c.PrimaryCta) ? "Get started" : c.PrimaryCta)}"",
  secondaryCta: ""{EscapeTsString(string.IsNullOrWhiteSpace(c.SecondaryCta) ? "Learn more" : c.SecondaryCta)}"",
  headingFontCss: ""{EscapeTsString(headingCss)}"",
  bodyFontCss: ""{EscapeTsString(bodyCss)}"",
  bgHex: ""{c.BgHex}"",
  surfaceHex: ""{c.SurfaceHex}"",
  primaryHex: ""{c.PrimaryHex}"",
  accentHex: ""{c.AccentHex}"",
  textHex: ""{c.TextHex}"",
  mutedHex: ""{c.MutedHex}"",
  radiusPx: {c.RadiusPx.ToString(CultureInfo.InvariantCulture)},
  themeMode: ""{(c.ThemeMode == "dark" ? "dark" : "light")}"",
  animationKey: ""{c.AnimationKey}"",
}};

export function applyDesignTokens(root: HTMLElement, cfg: DesignThemeConfig): void {{
  root.style.setProperty(""--ui-bg"", cfg.bgHex);
  root.style.setProperty(""--ui-surface"", cfg.surfaceHex);
  root.style.setProperty(""--ui-primary"", cfg.primaryHex);
  root.style.setProperty(""--ui-accent"", cfg.accentHex);
  root.style.setProperty(""--ui-text"", cfg.textHex);
  root.style.setProperty(""--ui-muted"", cfg.mutedHex);
  root.style.setProperty(""--ui-radius"", `${{cfg.radiusPx}}px`);
  root.style.setProperty(""--ui-font-display"", cfg.headingFontCss);
  root.style.setProperty(""--ui-font-body"", cfg.bodyFontCss);
}}

export function mountDesign(container: HTMLElement, overrides: Partial<DesignThemeConfig> = {{}}): HTMLElement {{
  const cfg: DesignThemeConfig = {{ ...defaultConfig, ...overrides }};
  const stage = document.createElement(""section"");
  applyDesignTokens(stage, cfg);
  stage.dataset.theme = cfg.themeMode;
  stage.style.maxWidth = ""{(isMobile ? "390px" : "920px")}"";
  stage.style.margin = ""0 auto"";
  stage.style.padding = ""28px"";
  stage.style.background = ""var(--ui-bg)"";
  stage.style.color = ""var(--ui-text)"";
  stage.style.fontFamily = ""var(--ui-font-body)"";
  stage.style.borderRadius = ""calc(var(--ui-radius) + 6px)"";
  stage.style.border = ""1px solid rgba(127, 127, 127, 0.2)"";

  const header = document.createElement(""header"");
  header.style.display = ""flex"";
  header.style.justifyContent = ""space-between"";
  header.style.paddingBottom = ""14px"";
  header.style.marginBottom = ""20px"";
  header.style.borderBottom = ""1px solid rgba(127, 127, 127, 0.18)"";
  header.style.fontSize = ""14px"";
  header.style.fontWeight = ""600"";

  const brand = document.createElement(""span"");
  brand.textContent = cfg.brandName;
  header.appendChild(brand);

  const heading = document.createElement(""h1"");
  heading.textContent = cfg.headline;
  heading.style.fontFamily = ""var(--ui-font-display)"";
  heading.style.fontSize = ""clamp(1.85rem, 4.5vw, 3.25rem)"";
  heading.style.lineHeight = ""1.02"";
  heading.style.margin = ""0 0 12px"";

  const sub = document.createElement(""p"");
  sub.textContent = cfg.subheadline;
  sub.style.color = ""var(--ui-muted)"";
  sub.style.margin = ""0 0 24px"";

  const actions = document.createElement(""div"");
  actions.style.display = ""flex"";
  actions.style.flexWrap = ""wrap"";
  actions.style.gap = ""10px"";

  const primary = document.createElement(""a"");
  primary.href = ""#"";
  primary.textContent = cfg.primaryCta;
  primary.style.background = ""var(--ui-primary)"";
  primary.style.color = ""var(--ui-bg)"";
  primary.style.padding = ""12px 20px"";
  primary.style.borderRadius = ""var(--ui-radius)"";
  primary.style.fontWeight = ""600"";
  primary.style.textDecoration = ""none"";

  const secondary = document.createElement(""a"");
  secondary.href = ""#"";
  secondary.textContent = cfg.secondaryCta;
  secondary.style.background = ""var(--ui-surface)"";
  secondary.style.color = ""var(--ui-text)"";
  secondary.style.padding = ""12px 18px"";
  secondary.style.borderRadius = ""var(--ui-radius)"";
  secondary.style.fontWeight = ""600"";
  secondary.style.textDecoration = ""none"";

  actions.append(primary, secondary);
  stage.append(header, heading);
  if (cfg.subheadline) stage.appendChild(sub);
  stage.appendChild(actions);

  container.replaceChildren(stage);
  return stage;
}}

// Source design: {EscapeTsString(title)}";
    }

    private static string BuildDesignAiPrompt(
        string title,
        string templateKey,
        DesignConfig c,
        FontRecord? headingFont,
        FontRecord? bodyFont,
        string headingCss,
        string bodyCss,
        string referenceHtmlCss,
        IReadOnlyList<AnimationRecord>? animations)
    {
        var ratio = ColorContrastHelper.CalculateRatio(c.TextHex, c.BgHex);
        var wcag = ColorContrastHelper.GetWcagBadge(ratio);
        var isMobile = templateKey.StartsWith("mobile-", StringComparison.OrdinalIgnoreCase);
        var tokensCss = CatalogService.BuildDesignCssTokens(c, headingCss, bodyCss);

        var sb = new StringBuilder();
        sb.AppendLine($"You are a senior frontend & design engineer. Build a production-ready, responsive {(isMobile ? "mobile (390px)" : "web (max-width 960px)")} interface that replicates \"{title}\" near-exact (template: `{templateKey}`).");
        sb.AppendLine();
        sb.AppendLine("## 1. Exact Design Tokens (Use Verbatim)");
        sb.AppendLine("```css");
        sb.AppendLine(tokensCss);
        sb.AppendLine("```");
        sb.AppendLine($"- Theme mode: `{c.ThemeMode}` | Text/Bg Contrast: `{ColorContrastHelper.FormatRatio(ratio)} ({wcag})`");
        sb.AppendLine($"- Heading font: `{c.HeadingFont}`" + (string.IsNullOrWhiteSpace(headingFont?.GoogleFontsUrl) ? string.Empty : $" — load `{headingFont.GoogleFontsUrl}`"));
        sb.AppendLine($"- Body font: `{c.BodyFont}`" + (string.IsNullOrWhiteSpace(bodyFont?.GoogleFontsUrl) ? string.Empty : $" — load `{bodyFont.GoogleFontsUrl}`"));

        var motionAssignments = new List<(string Target, string Key)>();
        if (c.AnimationKey != "none") motionAssignments.Add(("Page", c.AnimationKey));
        if (c.Blocks.Count == 0)
        {
            if (c.HeadingAnimationKey != "none") motionAssignments.Add(("Heading", c.HeadingAnimationKey));
            if (c.CtaAnimationKey != "none") motionAssignments.Add(("CTA Buttons", c.CtaAnimationKey));
        }

        sb.AppendLine();
        if (c.Blocks.Count > 0)
        {
            sb.AppendLine($"## 2. Exact Page Layout Blueprint ({c.Blocks.Count} Composed Sections in Order)");
            for (var i = 0; i < c.Blocks.Count; i++)
            {
                var b = c.Blocks[i];
                var sectionLabel = $"Section {i + 1} ({b.Type})";
                if (b.AnimationKey != "none") motionAssignments.Add((sectionLabel, b.AnimationKey));
                if (b.HeadingAnimationKey != "none") motionAssignments.Add(($"{sectionLabel} Heading", b.HeadingAnimationKey));
                if (b.CtaAnimationKey != "none") motionAssignments.Add(($"{sectionLabel} CTA", b.CtaAnimationKey));

                var motionNote = b.AnimationKey != "none" ? $" · motion: {EditorMotionPresets.GetLabel(b.AnimationKey, animations)}" : string.Empty;
                sb.AppendLine($"{i + 1}. [{b.Type} / variant: {b.Variant}{motionNote}] Heading: \"{b.Heading}\"");
                if (!string.IsNullOrWhiteSpace(b.Eyebrow))
                {
                    sb.AppendLine($"   - Eyebrow: \"{b.Eyebrow}\"");
                }
                if (!string.IsNullOrWhiteSpace(b.Body))
                {
                    sb.AppendLine($"   - Body: \"{b.Body}\"");
                }
                if (!string.IsNullOrWhiteSpace(b.PrimaryCta))
                {
                    sb.AppendLine($"   - Primary CTA: \"{b.PrimaryCta}\"");
                }
                if (!string.IsNullOrWhiteSpace(b.SecondaryCta))
                {
                    sb.AppendLine($"   - Secondary CTA: \"{b.SecondaryCta}\"");
                }
                if (b.Items.Count > 0)
                {
                    sb.AppendLine($"   - Items ({b.Items.Count}):");
                    for (var j = 0; j < b.Items.Count; j++)
                    {
                        var it = b.Items[j];
                        if (it.AnimationKey != "none")
                        {
                            motionAssignments.Add(($"{sectionLabel} Item {j + 1} ({it.Title})", it.AnimationKey));
                        }
                        var parts = new List<string>();
                        if (!string.IsNullOrWhiteSpace(it.Title)) parts.Add(it.Title);
                        if (!string.IsNullOrWhiteSpace(it.Value)) parts.Add(it.Value);
                        if (!string.IsNullOrWhiteSpace(it.Subtitle)) parts.Add(it.Subtitle);
                        if (it.AnimationKey != "none") parts.Add($"[motion: {EditorMotionPresets.GetLabel(it.AnimationKey, animations)}]");
                        if (parts.Count > 0)
                        {
                            sb.AppendLine($"     * {string.Join(" — ", parts)}");
                        }
                    }
                }
            }
        }
        else
        {
            sb.AppendLine($"## 2. Exact Template Blueprint (`{templateKey}`)");
            sb.AppendLine($"- Structure: {DescribeTemplateBlueprint(templateKey)}");
            sb.AppendLine($"- Brand: \"{c.BrandName}\"");
            sb.AppendLine($"- Headline: \"{c.Headline}\"");
            if (!string.IsNullOrWhiteSpace(c.Subheadline))
            {
                sb.AppendLine($"- Subheadline: \"{c.Subheadline}\"");
            }
            sb.AppendLine($"- Primary CTA: \"{c.PrimaryCta}\"");
            if (!string.IsNullOrWhiteSpace(c.SecondaryCta))
            {
                sb.AppendLine($"- Secondary CTA: \"{c.SecondaryCta}\"");
            }
        }

        if (motionAssignments.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("## 3. MANDATORY ANIMATIONS (MUST IMPLEMENT EVERY TARGET — DO NOT OMIT OR SUBSTITUTE)");
            var emittedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (target, key) in motionAssignments)
            {
                var opt = EditorMotionPresets.FindOption(key, animations);
                var label = opt?.Title ?? key;
                var group = opt?.Group ?? "Library Motion";
                var trigger = opt?.TriggerType ?? "hover";
                sb.AppendLine($"- Target `{target}` -> **{label}** (`{key}`, {group}, trigger: `{trigger}`)");
                sb.AppendLine($"  Mechanics: {DescribeMotionContract(key)}");
            }

            foreach (var (_, key) in motionAssignments)
            {
                if (!emittedKeys.Add(key))
                {
                    continue;
                }

                var opt = EditorMotionPresets.FindOption(key, animations);
                if (opt is not null && !string.IsNullOrWhiteSpace(opt.CssSnippet))
                {
                    sb.AppendLine();
                    sb.AppendLine($"Reference CSS for `{opt.Title}` (`{opt.Key}`):");
                    sb.AppendLine("```css");
                    sb.AppendLine(opt.CssSnippet.Trim());
                    sb.AppendLine("```");
                }

                sb.AppendLine();
                sb.AppendLine($"Sample TypeScript / Motion Code for `{opt?.Title ?? key}` (`{key}`):");
                sb.AppendLine("```ts");
                sb.AppendLine(BuildMotionSampleCode(key));
                sb.AppendLine("```");
            }
        }

        sb.AppendLine();
        sb.AppendLine("## Reference HTML + CSS Baseline (Match Structure & Tokens Closely)");
        sb.AppendLine("```html");
        sb.AppendLine(referenceHtmlCss.Trim());
        sb.AppendLine("```");

        sb.AppendLine();
        sb.AppendLine("## Design & Engineering Principles (Non-Negotiable)");
        sb.AppendLine("- Preserve exact token colors, typography scale (`text-wrap: balance` on headings, `-0.03em` display tracking), corner radius, and quiet hairline borders (`1px solid color-mix(in srgb, var(--ui-text) 14%, transparent)`).");
        sb.AppendLine("- Avoid generic AI slop: no unrequested neon gradients, no drop-shadow glow blobs, no placeholder lorem ipsum.");
        sb.AppendLine("- Use semantic HTML landmarks, visible `:focus-visible` outlines, 44x44px touch targets on mobile, and `font-variant-numeric: tabular-nums` on numeric metrics.");
        sb.AppendLine("- Give buttons immediate `:active { transform: scale(0.97); transition: transform 100ms ease-out; }` tactile press feedback.");
        if (motionAssignments.Count > 0)
        {
            sb.AppendLine("- MUST wire up working CSS `@keyframes`/transitions and JS/Motion handlers (`pointermove`, `pointerenter`, `click`, or `IntersectionObserver`) matching the sample code above for every target in `MANDATORY ANIMATIONS`.");
        }
        sb.AppendLine("- Respect `@media (prefers-reduced-motion: reduce)` and keep text contrast >= 4.5:1.");
        return sb.ToString().TrimEnd();
    }

    private static string DescribeTemplateBlueprint(string templateKey) => templateKey switch
    {
        "analytics-ledger" => "Top brand bar + display headline + 3-column KPI metric cards (`tabular-nums`) + weekly bar chart card.",
        "tiered-pricing" => "Top brand bar + headline + 3-column pricing grid with center featured tier inverted (`--ui-primary` bg, `--ui-bg` ink, `--ui-accent` CTA).",
        "mobile-wallet" => "Compact 390px mobile frame + high-contrast balance card (`--ui-primary` bg) + accent action button.",
        "kanban-sprint" => "Top bar + 3-column sprint board (`To do`, `In progress`, `Done`) using `--ui-surface` cards.",
        "bento-feature-grid" => "Asymmetric 3-column bento feature grid highlighting primary system plate + secondary stat cards.",
        "split-auth" => "2-column split layout: left clean form stack (inputs + primary CTA), right full-bleed architectural visual.",
        "creative-portfolio" => "Editorial header + numbered monochrome project index rows separated by subtle hairline dividers.",
        "brutalist-event" => "High-contrast framed ticket card with `2px solid var(--ui-primary)` border and `4px 4px 0` hard offset shadow.",
        "terminal-cli" => "Monospace terminal card (`ui-monospace`) showing command snippet + crisp status output.",
        _ => "Top bar with accent dot + display headline + muted subheadline (`max-width: 54ch`) + primary and secondary CTA button pair."
    };

    private static string BuildMotionSampleCode(string key) => key.ToLowerInvariant() switch
    {
        "magnetic-pill" or "magnetic-cta" or "magnetic-nudge" =>
@"import { animate } from ""motion"";

export function attachMagnetic(el: HTMLElement) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  el.addEventListener(""pointermove"", (e) => {
    const r = el.getBoundingClientRect();
    const dx = Math.max(-14, Math.min(14, (e.clientX - (r.left + r.width / 2)) * 0.28));
    const dy = Math.max(-10, Math.min(10, (e.clientY - (r.top + r.height / 2)) * 0.28));
    animate(el, { x: dx, y: dy }, { type: ""spring"", bounce: 0, duration: 0.18 });
  });
  el.addEventListener(""pointerleave"", () => {
    animate(el, { x: 0, y: 0, scale: 1 }, { type: ""spring"", bounce: 0.25, duration: 0.42 });
  });
  el.addEventListener(""pointerdown"", () => animate(el, { scale: 0.96 }, { duration: 0.1 }));
  el.addEventListener(""pointerup"", () => animate(el, { scale: 1 }, { type: ""spring"", bounce: 0.2, duration: 0.28 }));
}",
        "tilt-card-3d" or "tilt-hover" =>
@"import { animate } from ""motion"";

export function attachTiltCard(card: HTMLElement) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  card.style.transformStyle = ""preserve-3d"";
  card.addEventListener(""pointermove"", (e) => {
    const r = card.getBoundingClientRect();
    const nx = ((e.clientX - r.left) / r.width) * 2 - 1;
    const ny = ((e.clientY - r.top) / r.height) * 2 - 1;
    animate(card, { rotateX: -ny * 9, rotateY: nx * 10 }, { type: ""spring"", bounce: 0, duration: 0.2 });
  });
  card.addEventListener(""pointerleave"", () => {
    animate(card, { rotateX: 0, rotateY: 0 }, { type: ""spring"", bounce: 0.15, duration: 0.42 });
  });
}",
        "shutter-reveal" or "shutter-clip" =>
@"import { animate, inView } from ""motion"";

export function attachShutterReveal(el: HTMLElement) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  inView(el, () => {
    animate(el, { clipPath: [""inset(0 0 100% 0)"", ""inset(0 0 0% 0)""], opacity: [0.35, 1] }, {
      duration: 0.52,
      ease: [0.76, 0, 0.24, 1],
    });
  });
}",
        "kinetic-word-reveal" =>
@"import { animate, stagger } from ""motion"";

export function runKineticWordReveal(words: HTMLElement[]) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  animate(words, { y: [22, 0], opacity: [0, 1] }, {
    delay: stagger(0.055),
    duration: 0.42,
    ease: [0.22, 1, 0.36, 1],
  });
}",
        "stagger-cascade" =>
@"import { animate, inView, stagger } from ""motion"";

export function attachStaggerCascade(container: HTMLElement, itemSelector = "".card"") {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  inView(container, () => {
    const items = [...container.querySelectorAll<HTMLElement>(itemSelector)];
    animate(items, { y: [12, 0], opacity: [0, 1] }, {
      delay: stagger(0.05),
      duration: 0.4,
      ease: [0.22, 1, 0.36, 1],
    });
  });
}",
        "morphing-tabs" or "tab-slide" or "pill-tab-glide" =>
@"import { animate } from ""motion"";

export function moveActivePill(pill: HTMLElement, activeTab: HTMLElement) {
  const x = activeTab.offsetLeft - 4;
  const width = activeTab.offsetWidth;
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) {
    pill.style.width = `${width}px`;
    pill.style.transform = `translateX(${x}px)`;
    return;
  }
  animate(pill, { x, width }, { type: ""spring"", bounce: 0.16, duration: 0.34 });
}",
        "magnification-dock" =>
@"import { animate } from ""motion"";

export function attachMagnificationDock(dock: HTMLElement, items: HTMLElement[]) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  items.forEach((item, idx) => {
    item.addEventListener(""pointerenter"", () => {
      items.forEach((other, i) => {
        const d = Math.abs(i - idx);
        animate(other, { scale: d === 0 ? 1.36 : d === 1 ? 1.16 : 1, y: d === 0 ? -7 : d === 1 ? -2 : 0 }, { type: ""spring"", bounce: 0.18, duration: 0.28 });
      });
    });
  });
  dock.addEventListener(""pointerleave"", () => {
    items.forEach((item) => animate(item, { scale: 1, y: 0 }, { type: ""spring"", bounce: 0.15, duration: 0.34 }));
  });
}",
        "expanding-stack" =>
@"import { animate } from ""motion"";

export function toggleCardStack(cards: HTMLElement[], expanded: boolean) {
  cards.forEach((card, idx) => {
    const y = expanded ? idx * 46 : idx * 8;
    const scale = expanded ? 1 : 1 - idx * 0.045;
    const opacity = expanded ? 1 : 1 - idx * 0.14;
    if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) {
      card.style.transform = `translateY(${y}px) scale(${scale})`;
      card.style.opacity = String(opacity);
      return;
    }
    animate(card, { y, scale, opacity }, { type: ""spring"", bounce: 0.14, duration: 0.38, delay: idx * 0.03 });
  });
}",
        "rolling-counter" =>
@"import { animate } from ""motion"";

export function animateCounterUpdate(el: HTMLElement, nextFormatted: string) {
  el.textContent = nextFormatted;
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  animate(el, { y: [10, 0], opacity: [0.35, 1] }, { type: ""spring"", bounce: 0.12, duration: 0.32 });
}",
        "morphing-command-pill" =>
@"import { animate } from ""motion"";

export function toggleCommandPill(actions: HTMLElement[], open: boolean) {
  actions.forEach((el, idx) => {
    el.hidden = !open;
    if (open && !window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) {
      animate(el, { opacity: [0, 1], x: [-8, 0] }, { type: ""spring"", bounce: 0.14, duration: 0.28, delay: idx * 0.04 });
    }
  });
}",
        "press-detent" =>
@"import { animate } from ""motion"";

export function attachPressDetent(el: HTMLElement) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  el.addEventListener(""pointerdown"", () => animate(el, { scale: 0.97 }, { duration: 0.1, ease: ""easeOut"" }));
  el.addEventListener(""pointerup"", () => animate(el, { scale: 1 }, { type: ""spring"", bounce: 0.2, duration: 0.26 }));
}",
        _ =>
@"import { animate } from ""motion"";

export function attachSpringHover(el: HTMLElement) {
  if (window.matchMedia(""(prefers-reduced-motion: reduce)"").matches) return;
  el.addEventListener(""pointerenter"", () => animate(el, { y: -4, scale: 1.02 }, { type: ""spring"", bounce: 0.2, duration: 0.3 }));
  el.addEventListener(""pointerleave"", () => animate(el, { y: 0, scale: 1 }, { type: ""spring"", bounce: 0.12, duration: 0.28 }));
}"
    };

    private static string DescribeMotionContract(string key) => key.ToLowerInvariant() switch
    {
        "magnetic-pill" or "magnetic-cta" or "magnetic-nudge" =>
            "On `pointermove`, translate toward cursor by `(dx * 0.28, dy * 0.28)` clamped to ±14px; on `pointerleave`, spring back to `(0, 0)` (bounce 0.25, 420ms); on `pointerdown`, scale to `0.96`.",
        "tilt-card-3d" or "tilt-hover" =>
            "Wrap in `perspective: 680px`; on `pointermove`, compute normalized cursor offsets (-1..1) and animate `rotateX(-ny * 9deg) rotateY(nx * 10deg)` with subtle specular highlight; on `pointerleave`, spring back to `0deg`.",
        "shutter-reveal" or "shutter-clip" =>
            "Animate `clip-path` from `inset(0 0 100% 0)` to `inset(0 0 0% 0)` and `opacity` from `0.35` to `1` over `520ms cubic-bezier(0.76, 0, 0.24, 1)` on mount/in-view.",
        "kinetic-word-reveal" =>
            "Wrap each word in an `overflow: hidden` inline-block mask and stagger-animate words from `translateY(22px); opacity: 0` to `translateY(0); opacity: 1` with `55ms` stagger and `420ms cubic-bezier(0.22, 1, 0.36, 1)`.",
        "stagger-cascade" =>
            "Stagger child items on mount/in-view by `50ms` each from `translateY(12px); opacity: 0` to `translateY(0); opacity: 1` over `400ms cubic-bezier(0.22, 1, 0.36, 1)`.",
        "spring-lift" or "spring-card" or "spring-card-lift" =>
            "On hover (`pointerenter`), elevate `translateY(-4px) scale(1.02)` with spring settle (`240ms cubic-bezier(0.22, 1, 0.36, 1)`); return smoothly to `0` on leave.",
        "press-detent" =>
            "On `:active` / `pointerdown`, immediately scale to `0.97` (`100ms ease-out`) and spring back to `1` on release.",
        "morphing-tabs" or "tab-slide" or "pill-tab-glide" =>
            "Render a shared active pill indicator behind tabs and spring-animate its `translateX` and `width` (`bounce: 0.16, 340ms`) to the clicked tab.",
        "magnification-dock" =>
            "On item hover/focus, spring-scale hovered item to `1.36` (`translateY(-7px)`), adjacent neighbors to `1.16` (`translateY(-2px)`), and reset all to `1` on dock leave.",
        "expanding-stack" =>
            "Toggle stacked cards on click between collapsed deck (`y: idx * 8px, scale: 1 - idx * 0.045`) and fanned list (`y: idx * 46px, scale: 1`) with `30ms` stagger spring.",
        "rolling-counter" =>
            "Use `font-variant-numeric: tabular-nums` and animate value changes with `translateY(10px -> 0)` + `opacity(0.35 -> 1)` spring settle (`320ms`).",
        "morphing-command-pill" =>
            "Toggle expanded action buttons on click with `40ms` staggered `translateX(-8px -> 0)` and `opacity(0 -> 1)` spring entrance.",
        _ =>
            "Animate GPU-composited `transform` and `opacity` using `cubic-bezier(0.22, 1, 0.36, 1)` (or spring physics) on the specified trigger and settle cleanly."
    };

    private static string GetAccentInk(string accentHex) =>
        ColorContrastHelper.CalculateRatio("#181715", accentHex)
        >= ColorContrastHelper.CalculateRatio("#FFFFFF", accentHex)
            ? "#181715"
            : "#FFFFFF";

    public static string ToPascalIdentifier(string? raw, string fallback)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return fallback;
        }

        var sb = new StringBuilder();
        var capitalizeNext = true;
        foreach (var ch in raw)
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(capitalizeNext ? char.ToUpperInvariant(ch) : ch);
                capitalizeNext = false;
            }
            else
            {
                capitalizeNext = true;
            }
        }

        if (sb.Length == 0)
        {
            return fallback;
        }

        if (char.IsDigit(sb[0]))
        {
            sb.Insert(0, "Ui");
        }

        return sb.ToString();
    }

    public static string EscapeTsString(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return string.Empty;
        }

        return raw
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal)
            .Replace("<", "\\u003C", StringComparison.Ordinal)
            .Replace(">", "\\u003E", StringComparison.Ordinal);
    }
}
