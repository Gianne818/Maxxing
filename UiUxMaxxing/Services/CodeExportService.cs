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
        FontRecord? bodyFont)
    {
        var c = EditorService.CloneConfig(rawConfig);
        var headingCss = !string.IsNullOrWhiteSpace(headingFont?.Family)
            ? headingFont.Family
            : $"'{c.HeadingFont.Replace("'", string.Empty)}', sans-serif";
        var bodyCss = !string.IsNullOrWhiteSpace(bodyFont?.Family)
            ? bodyFont.Family
            : $"'{c.BodyFont.Replace("'", string.Empty)}', sans-serif";

        var htmlCss = EditorService.BuildStandaloneHtml(title, templateKey, c, headingFont, bodyFont);
        var reactTsx = BuildDesignReactTsx(title, templateKey, c, headingCss, bodyCss);
        var typeScript = BuildDesignTypeScript(title, templateKey, c, headingCss, bodyCss);
        var aiPrompt = BuildDesignAiPrompt(title, templateKey, c, headingFont, bodyFont);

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

        var aiPrompt = $@"Implement the ""{item.Title}"" UI motion interaction.

Motion Spec:
- Platform: {(item.Platform == "app" ? "Mobile App" : "Web")}
- Category: {item.Category}
- Trigger: {item.TriggerType}
- Behavior: {item.Description}

CSS Reference:
```css
{item.CssSnippet}
```

Implementation Rules:
- Animate only GPU-composited properties (`transform`, `opacity`) — never layout properties (`width`, `height`, `top`, `left`).
- Keep feedback responsive (instant press scale `0.97`, critically damped spring or `cubic-bezier(0.22, 1, 0.36, 1)` settle).
- Support `@media (prefers-reduced-motion: reduce)` by disabling motion and keeping final state legible.";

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

        var aiPrompt = $@"Implement the ""{specimen.Title}"" interactive UI motion component ({specimen.DemoKey}).

Motion Spec:
- Platform: {(specimen.Platform == "app" ? "Mobile App" : "Web")}
- Category: {specimen.Category}
- Trigger: {specimen.TriggerType}
- Behavior: {specimen.Description}

CSS Reference:
```css
{specimen.CssSnippet}
```

Interaction & Engineering Rules:
- Use interruptible spring physics (critically damped by default, subtle overshoot only on momentum release).
- Animate GPU-composited `transform` and `opacity` only; keep instant `:active` / `pointerdown` feedback (`scale(0.97)`).
- Respect `@media (prefers-reduced-motion: reduce)` while preserving all functional click/tab/toggle states.";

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
            blocksArray.Append("      items: [");
            foreach (var it in b.Items)
            {
                blocksArray.Append($"{{ title: \"{EscapeTsString(it.Title)}\", value: \"{EscapeTsString(it.Value)}\", subtitle: \"{EscapeTsString(it.Subtitle)}\" }}, ");
            }
            blocksArray.AppendLine("],");
            blocksArray.AppendLine("    },");
        }
        blocksArray.AppendLine("  ];");

        return $@"import type {{ CSSProperties }} from ""react"";

export interface PageBlockItem {{
  title: string;
  value?: string;
  subtitle?: string;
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
  items?: PageBlockItem[];
}}

export interface {componentName}Props {{
  blocks?: PageBlockSpec[];
}}

export function {componentName}({{ blocks }}: {componentName}Props) {{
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
      {{activeBlocks.map((block) => (
        <section
          key={{block.id}}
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
          <h2 style={{{{ fontFamily: ""var(--ui-font-display)"", margin: ""4px 0 8px"" }}}}>{{block.heading}}</h2>
          {{block.body && <p style={{{{ margin: ""0 0 12px"", opacity: 0.85 }}}}>{{block.body}}</p>}}
          {{block.items && block.items.length > 0 && (
            <div style={{{{ display: ""grid"", gridTemplateColumns: ""repeat(auto-fit, minmax(170px, 1fr))"", gap: 12 }}}}>
              {{block.items.map((it, idx) => (
                <div key={{idx}} style={{{{ background: ""var(--ui-surface)"", color: ""var(--ui-text)"", padding: 14, borderRadius: ""var(--ui-radius)"" }}}}>
                  <div style={{{{ fontWeight: 600 }}}}>{{it.title}}</div>
                  {{it.value && <div style={{{{ fontSize: 22, fontWeight: 700, marginTop: 4 }}}}>{{it.value}}</div>}}
                  {{it.subtitle && <div style={{{{ fontSize: 13, color: ""var(--ui-muted)"", marginTop: 4 }}}}>{{it.subtitle}}</div>}}
                </div>
              ))}}
            </div>
          )}}
          {{block.primaryCta && (
            <a
              href=""#""
              style={{{{
                display: ""inline-block"",
                marginTop: 12,
                padding: ""10px 18px"",
                borderRadius: ""var(--ui-radius)"",
                background: ""var(--ui-accent)"",
                color: ""{accentInk}"",
                fontWeight: 700,
                textDecoration: ""none"",
              }}}}
            >
              {{block.primaryCta}}
            </a>
          )}}
        </section>
      ))}}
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
                blocksTs.Append($"    {{ id: \"{EscapeTsString(b.Id)}\", type: \"{EscapeTsString(b.Type)}\", variant: \"{EscapeTsString(b.Variant)}\", eyebrow: \"{EscapeTsString(b.Eyebrow)}\", heading: \"{EscapeTsString(b.Heading)}\", body: \"{EscapeTsString(b.Body)}\", primaryCta: \"{EscapeTsString(b.PrimaryCta)}\", items: [");
                foreach (var it in b.Items)
                {
                    blocksTs.Append($"{{ title: \"{EscapeTsString(it.Title)}\", value: \"{EscapeTsString(it.Value)}\", subtitle: \"{EscapeTsString(it.Subtitle)}\" }}, ");
                }
                blocksTs.AppendLine("] },");
            }
            blocksTs.Append("  ]");

            return $@"export interface EditorBlockItemSpec {{
  title: string;
  value?: string;
  subtitle?: string;
}}

export interface EditorBlockSpec {{
  id: string;
  type: string;
  variant: string;
  eyebrow: string;
  heading: string;
  body: string;
  primaryCta: string;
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
  blocks: {blocksTs},
}};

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
    const h = document.createElement(""h2"");
    h.textContent = block.heading;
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
        grid.appendChild(card);
      }}
      section.appendChild(grid);
    }}
    main.appendChild(section);
  }}

  container.replaceChildren(main);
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
        FontRecord? bodyFont)
    {
        var ratio = ColorContrastHelper.CalculateRatio(c.TextHex, c.BgHex);
        var wcag = ColorContrastHelper.GetWcagBadge(ratio);
        var isMobile = templateKey.StartsWith("mobile-", StringComparison.OrdinalIgnoreCase);

        var sb = new StringBuilder();
        sb.AppendLine($"Build a responsive {(isMobile ? "mobile (390px)" : "web")} UI component/page inspired by \"{title}\" (template: `{templateKey}`).");
        sb.AppendLine();
        sb.AppendLine("Design Tokens:");
        sb.AppendLine($"- Theme mode: {c.ThemeMode}");
        sb.AppendLine($"- Background (`--ui-bg`): {c.BgHex}");
        sb.AppendLine($"- Surface (`--ui-surface`): {c.SurfaceHex}");
        sb.AppendLine($"- Primary (`--ui-primary`): {c.PrimaryHex}");
        sb.AppendLine($"- Accent (`--ui-accent`): {c.AccentHex}");
        sb.AppendLine($"- Text (`--ui-text`): {c.TextHex} (Contrast {ColorContrastHelper.FormatRatio(ratio)} · {wcag})");
        sb.AppendLine($"- Muted (`--ui-muted`): {c.MutedHex}");
        sb.AppendLine($"- Corner radius (`--ui-radius`): {c.RadiusPx}px");
        sb.AppendLine();
        sb.AppendLine("Typography:");
        sb.AppendLine($"- Display / Heading font: {c.HeadingFont}" + (string.IsNullOrWhiteSpace(headingFont?.GoogleFontsUrl) ? string.Empty : $" ({headingFont.GoogleFontsUrl})"));
        sb.AppendLine($"- Body font: {c.BodyFont}" + (string.IsNullOrWhiteSpace(bodyFont?.GoogleFontsUrl) ? string.Empty : $" ({bodyFont.GoogleFontsUrl})"));
        sb.AppendLine();
        sb.AppendLine("Copy & Content:");
        sb.AppendLine($"- Brand: {c.BrandName}");
        sb.AppendLine($"- Headline: {c.Headline}");
        if (!string.IsNullOrWhiteSpace(c.Subheadline))
        {
            sb.AppendLine($"- Subheadline: {c.Subheadline}");
        }
        sb.AppendLine($"- Primary CTA: {c.PrimaryCta}");
        if (!string.IsNullOrWhiteSpace(c.SecondaryCta))
        {
            sb.AppendLine($"- Secondary CTA: {c.SecondaryCta}");
        }
        if (c.Blocks.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"Composed Sections ({c.Blocks.Count} blocks in order):");
            for (var i = 0; i < c.Blocks.Count; i++)
            {
                var b = c.Blocks[i];
                sb.AppendLine($"{i + 1}. [{b.Type} / {b.Variant}] {b.Heading}" + (b.Items.Count > 0 ? $" ({b.Items.Count} items)" : string.Empty));
            }
        }

        sb.AppendLine();
        sb.AppendLine("Engineering Requirements:");
        sb.AppendLine("- Expose all palette, typography, and radius values as CSS custom properties.");
        sb.AppendLine("- Use semantic HTML landmarks, visible `:focus-visible` states, and `font-variant-numeric: tabular-nums` on metrics.");
        sb.AppendLine("- Respect `@media (prefers-reduced-motion: reduce)` and keep contrast >= 4.5:1.");
        return sb.ToString().TrimEnd();
    }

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
