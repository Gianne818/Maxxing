using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using UiUxMaxxing.Models;
using PostgrestOperator = Supabase.Postgrest.Constants.Operator;

namespace UiUxMaxxing.Services;

/// <summary>
/// Manages Design Editor configuration cloning, Supabase saved_designs CRUD,
/// and sanitized standalone HTML/CSS export across all 12 templates.
/// </summary>
public sealed partial class EditorService
{
    private readonly SupabaseClientFactory _clientFactory;
    private readonly SupabaseSessionService _session;
    private readonly ILogger<EditorService> _logger;

    public EditorService(
        SupabaseClientFactory clientFactory,
        SupabaseSessionService session,
        ILogger<EditorService> logger)
    {
        _clientFactory = clientFactory;
        _session = session;
        _logger = logger;
    }

    public static DesignConfig CloneConfig(DesignConfig src) => new()
    {
        BrandName = src.BrandName,
        Headline = src.Headline,
        Subheadline = src.Subheadline,
        PrimaryCta = src.PrimaryCta,
        SecondaryCta = src.SecondaryCta,
        HeadingFont = src.HeadingFont,
        BodyFont = src.BodyFont,
        BgHex = SanitizeHexColor(src.BgHex, "#E8E8E3"),
        SurfaceHex = SanitizeHexColor(src.SurfaceHex, "#DCDCD6"),
        PrimaryHex = SanitizeHexColor(src.PrimaryHex, "#181715"),
        AccentHex = SanitizeHexColor(src.AccentHex, "#BFB21A"),
        TextHex = SanitizeHexColor(src.TextHex, "#181715"),
        MutedHex = SanitizeHexColor(src.MutedHex, "#43423D"),
        RadiusPx = Math.Clamp(src.RadiusPx, 0, 28),
        ThemeMode = string.Equals(src.ThemeMode, "dark", StringComparison.OrdinalIgnoreCase) ? "dark" : "light",
        ImagePath = src.ImagePath,
        ImageAlt = src.ImageAlt,
        AnimationKey = EditorMotionPresets.Normalize(src.AnimationKey),
        HeadingAnimationKey = EditorMotionPresets.Normalize(src.HeadingAnimationKey),
        CtaAnimationKey = EditorMotionPresets.Normalize(src.CtaAnimationKey),
        Blocks = src.Blocks
            .Select(b => new EditorBlock
            {
                Id = string.IsNullOrWhiteSpace(b.Id) ? Guid.NewGuid().ToString("N")[..8] : b.Id,
                Type = string.IsNullOrWhiteSpace(b.Type) ? "hero" : b.Type.Trim().ToLowerInvariant(),
                Variant = string.IsNullOrWhiteSpace(b.Variant) ? "default" : b.Variant.Trim().ToLowerInvariant(),
                Eyebrow = b.Eyebrow ?? string.Empty,
                Heading = b.Heading ?? string.Empty,
                Body = b.Body ?? string.Empty,
                PrimaryCta = b.PrimaryCta ?? string.Empty,
                SecondaryCta = b.SecondaryCta ?? string.Empty,
                AnimationKey = EditorMotionPresets.Normalize(b.AnimationKey),
                HeadingAnimationKey = EditorMotionPresets.Normalize(b.HeadingAnimationKey),
                CtaAnimationKey = EditorMotionPresets.Normalize(b.CtaAnimationKey),
                Items = (b.Items ?? [])
                    .Select(it => new EditorBlockItem
                    {
                        Title = it.Title ?? string.Empty,
                        Value = it.Value ?? string.Empty,
                        Subtitle = it.Subtitle ?? string.Empty,
                        AnimationKey = EditorMotionPresets.Normalize(it.AnimationKey)
                    })
                    .ToList()
            })
            .ToList()
    };

    public async Task<IReadOnlyList<SavedDesignRecord>> GetUserSavedDesignsAsync()
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return [];
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            var res = await client
                .From<SavedDesignRecord>()
                .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
                .Get();

            return res.Models
                .OrderByDescending(s => s.UpdatedAt)
                .ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load saved designs for user {UserId}", _session.UserId);
            return [];
        }
    }

    public async Task<SavedDesignRecord?> GetSavedDesignByIdAsync(Guid id)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return null;
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            return await client
                .From<SavedDesignRecord>()
                .Filter("id", PostgrestOperator.Equals, id.ToString())
                .Single();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Saved design {SavedId} could not be fetched.", id);
            return null;
        }
    }

    public async Task<SavedDesignRecord> SaveDesignAsync(
        Guid? existingId,
        Guid? baseDesignId,
        string title,
        string templateKey,
        DesignConfig config)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to save designs to your account.");
        }

        var cleanTitle = string.IsNullOrWhiteSpace(title) ? "Untitled Design" : title.Trim();
        if (cleanTitle.Length > 120)
        {
            cleanTitle = cleanTitle[..120];
        }

        var sanitizedConfig = CloneConfig(config);
        var now = DateTimeOffset.UtcNow;
        var client = await _clientFactory.GetClientAsync();

        var record = new SavedDesignRecord
        {
            Id = existingId ?? Guid.Empty,
            UserId = _session.UserId.Value,
            BaseDesignId = baseDesignId,
            Title = cleanTitle,
            TemplateKey = string.IsNullOrWhiteSpace(templateKey) ? "saas-editorial" : templateKey.Trim(),
            EditorConfig = sanitizedConfig,
            UpdatedAt = now,
            CreatedAt = now
        };

        var response = existingId.HasValue
            ? await client.From<SavedDesignRecord>().Update(record)
            : await client.From<SavedDesignRecord>().Insert(record);

        return response.Models.FirstOrDefault() ?? record;
    }

    public async Task DeleteSavedDesignAsync(Guid id)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to manage saved designs.");
        }

        var client = await _clientFactory.GetClientAsync();
        await client
            .From<SavedDesignRecord>()
            .Filter("id", PostgrestOperator.Equals, id.ToString())
            .Delete();
    }

    public static string SanitizeHexColor(string? value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        var trimmed = value.Trim();
        return HexColorRegex().IsMatch(trimmed) ? trimmed.ToUpperInvariant() : fallback;
    }

    public static string BuildSafeFileName(string? title, string extension)
    {
        var raw = string.IsNullOrWhiteSpace(title) ? "uiux-maxxing-design" : title.Trim().ToLowerInvariant();
        var slug = NonFileNameCharsRegex().Replace(raw, "-").Trim('-');
        if (string.IsNullOrEmpty(slug))
        {
            slug = "uiux-maxxing-design";
        }

        var cleanExt = extension.TrimStart('.');
        return $"{slug}.{cleanExt}";
    }

    public static string BuildStandaloneHtml(
        string title,
        string templateKey,
        DesignConfig rawConfig,
        FontRecord? headingFont,
        FontRecord? bodyFont,
        IReadOnlyList<AnimationRecord>? animations = null)
    {
        var c = CloneConfig(rawConfig);
        var headingCss = !string.IsNullOrWhiteSpace(headingFont?.Family)
            ? headingFont.Family
            : $"'{WebUtility.HtmlEncode(c.HeadingFont)}', sans-serif";
        var bodyCss = !string.IsNullOrWhiteSpace(bodyFont?.Family)
            ? bodyFont.Family
            : $"'{WebUtility.HtmlEncode(c.BodyFont)}', sans-serif";

        var tokens = CatalogService.BuildDesignCssTokens(c, headingCss, bodyCss);
        var encodedTitle = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(title) ? c.BrandName : title);
        var brand = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(c.BrandName) ? "Studio Specimen" : c.BrandName);
        var headline = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(c.Headline) ? "Interface Architecture" : c.Headline);
        var subheadline = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(c.Subheadline) ? string.Empty : c.Subheadline);
        var primaryCta = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(c.PrimaryCta) ? "Get started" : c.PrimaryCta);
        var secondaryCta = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(c.SecondaryCta) ? "Learn more" : c.SecondaryCta);

        var accentInk = ColorContrastHelper.CalculateRatio("#181715", c.AccentHex)
            >= ColorContrastHelper.CalculateRatio("#FFFFFF", c.AccentHex)
            ? "#181715"
            : "#FFFFFF";

        var isMobile = templateKey.StartsWith("mobile-", StringComparison.OrdinalIgnoreCase);

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\">");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        sb.AppendLine($"  <title>{encodedTitle}</title>");

        if (!string.IsNullOrWhiteSpace(headingFont?.GoogleFontsUrl))
        {
            sb.AppendLine($"  <link rel=\"stylesheet\" href=\"{WebUtility.HtmlEncode(headingFont.GoogleFontsUrl)}\">");
        }
        if (!string.IsNullOrWhiteSpace(bodyFont?.GoogleFontsUrl)
            && !string.Equals(bodyFont.GoogleFontsUrl, headingFont?.GoogleFontsUrl, StringComparison.OrdinalIgnoreCase))
        {
            sb.AppendLine($"  <link rel=\"stylesheet\" href=\"{WebUtility.HtmlEncode(bodyFont.GoogleFontsUrl)}\">");
        }

        sb.AppendLine("  <style>");
        sb.AppendLine(tokens);
        sb.AppendLine("    * { box-sizing: border-box; }");
        sb.AppendLine("    body { margin: 0; font-family: var(--ui-font-body); background: var(--ui-bg); color: var(--ui-text); padding: 40px 20px; }");
        sb.AppendLine($"    .stage {{ max-width: {(isMobile ? "390px" : "920px")}; margin: 0 auto; background: var(--ui-bg); border: 1px solid rgba(127,127,127,0.2); border-radius: calc(var(--ui-radius) + 6px); padding: 28px; }}");
        sb.AppendLine("    .topbar { display: flex; justify-content: space-between; align-items: center; padding-bottom: 14px; border-bottom: 1px solid rgba(127,127,127,0.18); font-size: 14px; font-weight: 600; margin-bottom: 24px; }");
        sb.AppendLine("    .dot { display: inline-block; width: 10px; height: 10px; border-radius: 999px; background: var(--ui-accent); margin-right: 8px; }");
        sb.AppendLine("    h1 { font-family: var(--ui-font-display); font-size: clamp(1.85rem, 4.5vw, 3.25rem); line-height: 1.02; letter-spacing: -0.03em; margin: 0 0 12px; }");
        sb.AppendLine("    .sub { font-size: 17px; line-height: 1.5; color: var(--ui-muted); margin: 0 0 24px; max-width: 54ch; }");
        sb.AppendLine("    .actions { display: flex; flex-wrap: wrap; gap: 10px; margin-bottom: 24px; }");
        sb.AppendLine("    .btn-main { display: inline-block; background: var(--ui-primary); color: var(--ui-bg); text-decoration: none; font-weight: 600; padding: 12px 20px; border-radius: var(--ui-radius); }");
        sb.AppendLine($"    .btn-accent {{ display: inline-block; background: var(--ui-accent); color: {accentInk}; text-decoration: none; font-weight: 700; padding: 12px 20px; border-radius: var(--ui-radius); }}");
        sb.AppendLine("    .btn-alt { display: inline-block; background: var(--ui-surface); color: var(--ui-text); text-decoration: none; font-weight: 600; padding: 12px 18px; border-radius: var(--ui-radius); }");
        sb.AppendLine("    .grid-3 { display: grid; grid-template-columns: repeat(auto-fit, minmax(160px, 1fr)); gap: 12px; margin-top: 18px; }");
        sb.AppendLine("    .card { background: var(--ui-surface); padding: 18px; border-radius: var(--ui-radius); }");
        sb.AppendLine("    .muted { color: var(--ui-muted); font-size: 13px; }");
        sb.AppendLine("    .num { font-size: 24px; font-weight: 700; font-variant-numeric: tabular-nums; margin-top: 6px; }");
        var usedAnimKeys = CollectUsedAnimationKeys(c);
        if (usedAnimKeys.Count > 0)
        {
            sb.AppendLine("    @keyframes mx-fade-rise { from { opacity: 0; transform: translateY(14px); } to { opacity: 1; transform: translateY(0); } }");
            sb.AppendLine("    @keyframes mx-shutter { from { opacity: 0.35; clip-path: inset(0 0 100% 0); } to { opacity: 1; clip-path: inset(0 0 0% 0); } }");
            sb.AppendLine("    [data-anim=\"fade-rise\"], [data-anim=\"modal-rise\"], [data-anim=\"toast-settle\"], [data-anim=\"stagger-cascade\"], [data-anim=\"kinetic-word-reveal\"] { animation: mx-fade-rise 420ms cubic-bezier(0.22, 1, 0.36, 1) both; }");
            sb.AppendLine("    [data-anim=\"shutter-reveal\"], [data-anim=\"shutter-clip\"] { animation: mx-shutter 520ms cubic-bezier(0.76, 0, 0.24, 1) both; }");
            sb.AppendLine("    [data-anim=\"spring-lift\"], [data-anim=\"spring-card\"], [data-anim=\"spring-card-lift\"] { transition: transform 240ms cubic-bezier(0.22, 1, 0.36, 1); }");
            sb.AppendLine("    [data-anim=\"spring-lift\"]:hover, [data-anim=\"spring-card\"]:hover, [data-anim=\"spring-card-lift\"]:hover { transform: translateY(-4px) scale(1.015); }");
            sb.AppendLine("    [data-anim=\"magnetic-cta\"], [data-anim=\"magnetic-pill\"], [data-anim=\"magnetic-nudge\"], [data-anim=\"press-detent\"] { transition: transform 140ms ease-out; }");
            sb.AppendLine("    [data-anim=\"magnetic-cta\"]:hover, [data-anim=\"magnetic-pill\"]:hover, [data-anim=\"magnetic-nudge\"]:hover { transform: translateY(-2px) scale(1.02); }");
            sb.AppendLine("    [data-anim=\"press-detent\"]:active, [data-anim=\"magnetic-cta\"]:active, [data-anim=\"magnetic-pill\"]:active { transform: scale(0.97); }");
            sb.AppendLine("    [data-anim=\"tilt-hover\"], [data-anim=\"tilt-card-3d\"] { transition: transform 260ms cubic-bezier(0.22, 1, 0.36, 1); }");
            sb.AppendLine("    [data-anim=\"tilt-hover\"]:hover, [data-anim=\"tilt-card-3d\"]:hover { transform: perspective(700px) rotateX(-3deg) rotateY(4deg); }");
            foreach (var key in usedAnimKeys)
            {
                var opt = EditorMotionPresets.FindOption(key, animations);
                if (opt is not null && !string.IsNullOrWhiteSpace(opt.CssSnippet))
                {
                    var safeCss = opt.CssSnippet.Replace("</style", "<\\/style", StringComparison.OrdinalIgnoreCase);
                    sb.AppendLine($"    /* Library animation: {opt.Title} ({opt.Key}) */");
                    sb.AppendLine(safeCss);
                }
            }
            sb.AppendLine("    @media (prefers-reduced-motion: reduce) { [data-anim] { animation: none !important; transition: none !important; transform: none !important; } }");
        }
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        var stageAnimAttr = c.Blocks.Count == 0 && c.AnimationKey != "none" ? $" data-anim=\"{c.AnimationKey}\"" : string.Empty;
        sb.AppendLine($"  <main class=\"stage\"{stageAnimAttr}>");
        if (c.Blocks.Count > 0)
        {
            AppendComposedBlocksHtml(sb, c);
        }
        else
        {
            var headingAnimAttr = c.HeadingAnimationKey != "none" ? $" data-anim=\"{c.HeadingAnimationKey}\"" : string.Empty;
            var ctaAnimAttr = c.CtaAnimationKey != "none" ? $" data-anim=\"{c.CtaAnimationKey}\"" : string.Empty;
            sb.AppendLine($"    <header class=\"topbar\"><span><span class=\"dot\"></span>{brand}</span><span class=\"muted\">{WebUtility.HtmlEncode(c.HeadingFont)}</span></header>");
            sb.AppendLine($"    <h1{headingAnimAttr}>{headline}</h1>");
            if (!string.IsNullOrEmpty(subheadline))
            {
                sb.AppendLine($"    <p class=\"sub\">{subheadline}</p>");
            }

            switch (templateKey)
            {
                case "analytics-ledger":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Revenue</div><div class=\"num\">$48,920</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Payouts</div><div class=\"num\">1,420</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Retention</div><div class=\"num\">98.4%</div></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "tiered-pricing":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Solo</div><div class=\"num\">$0</div></div>");
                    sb.AppendLine($"      <div class=\"card\" style=\"background: var(--ui-primary); color: var(--ui-bg);\"><div>Studio</div><div class=\"num\">$19</div><div style=\"margin-top:12px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Agency</div><div class=\"num\">$49</div></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "mobile-wallet":
                    sb.AppendLine($"    <div class=\"card\" style=\"background: var(--ui-primary); color: var(--ui-bg);\"><div class=\"muted\" style=\"color: inherit; opacity: .78;\">Available balance</div><div class=\"num\">$12,480.50</div><div style=\"margin-top:14px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div></div>");
                    break;

                case "kanban-sprint":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">To do</div><p>Token audit &amp; type scale</p></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">In progress</div><p>Export flow QA</p></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Done</div><p>RLS security rules</p></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "changelog-feed":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">FEAT</div><p>Container-aware card grids</p></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">PERF</div><p>Zero-runtime token switching</p></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "bento-feature-grid":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine($"      <div class=\"card\"><div class=\"muted\">SYSTEM</div><div class=\"num\">20 Plates</div><div style=\"margin-top:12px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Fonts</div><div class=\"num\">28</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">WCAG</div><div class=\"num\">AAA</div></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "settings-billing":
                    sb.AppendLine("    <div class=\"card\"><div class=\"muted\">Monthly export quota</div><div class=\"num\">32 / 100 GB</div></div>");
                    sb.AppendLine($"    <div class=\"actions\" style=\"margin-top:18px;\"><a class=\"btn-main\"{ctaAnimAttr} href=\"#\">{primaryCta}</a><a class=\"btn-alt\"{ctaAnimAttr} href=\"#\">{secondaryCta}</a></div>");
                    break;

                case "brutalist-event":
                    sb.AppendLine($"    <div class=\"card\" style=\"border: 2px solid var(--ui-primary); box-shadow: 4px 4px 0 var(--ui-primary);\"><div class=\"muted\">NOV 29 · ADMIT ONE #048</div><div style=\"margin-top:14px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div></div>");
                    break;

                case "terminal-cli":
                    sb.AppendLine("    <pre class=\"card\" style=\"font-family: ui-monospace, monospace; overflow-x: auto;\"><code>$ npx maxxing init\n&#x2713; Ready in 140ms</code></pre>");
                    break;

                case "calendar-scheduler":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Tue 17</div><div class=\"num\">10:00</div></div>");
                    sb.AppendLine($"      <div class=\"card\" style=\"background: var(--ui-primary); color: var(--ui-bg);\"><div>Tue 17</div><div class=\"num\">11:30</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Tue 17</div><div class=\"num\">14:00</div></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "crm-data-table":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Northwind</div><div class=\"num\">$8,400</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Atelier Co</div><div class=\"num\">$4,200</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Relay Labs</div><div class=\"num\">$12,900</div></div>");
                    sb.AppendLine("    </section>");
                    break;

                case "mobile-weather":
                    sb.AppendLine("    <div class=\"card\"><div class=\"muted\">H: 21° · L: 13°</div><div class=\"num\">18°C</div></div>");
                    break;

                case "mobile-recipe-step":
                    sb.AppendLine("    <div class=\"card\"><div class=\"muted\">STEP 02 / 05</div><div class=\"num\">08:30</div></div>");
                    sb.AppendLine($"    <div class=\"actions\" style=\"margin-top:18px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div>");
                    break;

                case "mobile-fitness":
                    sb.AppendLine("    <section class=\"grid-3\">");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Readiness</div><div class=\"num\">92%</div></div>");
                    sb.AppendLine("      <div class=\"card\"><div class=\"muted\">Distance</div><div class=\"num\">42.5 km</div></div>");
                    sb.AppendLine("    </section>");
                    sb.AppendLine($"    <div class=\"actions\" style=\"margin-top:18px;\"><a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{primaryCta}</a></div>");
                    break;

                default:
                    sb.AppendLine("    <div class=\"actions\">");
                    sb.AppendLine($"      <a class=\"btn-main\"{ctaAnimAttr} href=\"#\">{primaryCta}</a>");
                    sb.AppendLine($"      <a class=\"btn-alt\"{ctaAnimAttr} href=\"#\">{secondaryCta}</a>");
                    sb.AppendLine("    </div>");
                    break;
            }
        }

        sb.AppendLine("  </main>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }

    private static List<string> CollectUsedAnimationKeys(DesignConfig c)
    {
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Add(string? k)
        {
            var n = EditorMotionPresets.Normalize(k);
            if (n != "none") keys.Add(n);
        }

        Add(c.AnimationKey);
        Add(c.HeadingAnimationKey);
        Add(c.CtaAnimationKey);
        foreach (var b in c.Blocks)
        {
            Add(b.AnimationKey);
            Add(b.HeadingAnimationKey);
            Add(b.CtaAnimationKey);
            foreach (var it in b.Items)
            {
                Add(it.AnimationKey);
            }
        }

        return keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static void AppendComposedBlocksHtml(StringBuilder sb, DesignConfig c)
    {
        foreach (var block in c.Blocks)
        {
            var heading = WebUtility.HtmlEncode(block.Heading);
            var eyebrow = WebUtility.HtmlEncode(block.Eyebrow);
            var body = WebUtility.HtmlEncode(block.Body);
            var cta1 = WebUtility.HtmlEncode(block.PrimaryCta);
            var cta2 = WebUtility.HtmlEncode(block.SecondaryCta);
            var resolvedAnim = block.AnimationKey != "none" ? block.AnimationKey : c.AnimationKey;
            var animAttr = resolvedAnim != "none" ? $" data-anim=\"{resolvedAnim}\"" : string.Empty;
            var headingAnimAttr = block.HeadingAnimationKey != "none" ? $" data-anim=\"{block.HeadingAnimationKey}\"" : string.Empty;
            var ctaAnimAttr = block.CtaAnimationKey != "none" ? $" data-anim=\"{block.CtaAnimationKey}\"" : string.Empty;

            switch (block.Type)
            {
                case "navbar":
                    sb.AppendLine($"    <header class=\"topbar\"{animAttr}>");
                    sb.AppendLine($"      <span{headingAnimAttr}><span class=\"dot\"></span>{heading}</span>");
                    sb.Append("      <nav style=\"display:flex;gap:14px;align-items:center;\">");
                    foreach (var it in block.Items)
                    {
                        var itemAnimAttr = it.AnimationKey != "none" ? $" data-anim=\"{it.AnimationKey}\"" : string.Empty;
                        sb.Append($"<a class=\"muted\"{itemAnimAttr} style=\"text-decoration:none;display:inline-block;\" href=\"#\">{WebUtility.HtmlEncode(it.Title)}</a>");
                    }
                    if (!string.IsNullOrWhiteSpace(block.PrimaryCta))
                    {
                        sb.Append($"<a class=\"btn-main\"{ctaAnimAttr} style=\"padding:7px 14px;\" href=\"#\">{cta1}</a>");
                    }
                    sb.AppendLine("</nav>");
                    sb.AppendLine("    </header>");
                    break;

                case "hero":
                    sb.AppendLine($"    <section{animAttr} style=\"padding: 20px 0; text-align: {(block.Variant == "centered" ? "center" : "left")};\">");
                    if (!string.IsNullOrWhiteSpace(block.Eyebrow))
                    {
                        sb.AppendLine($"      <p style=\"color: var(--ui-accent); font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: .08em;\">{eyebrow}</p>");
                    }
                    sb.AppendLine($"      <h1{headingAnimAttr}>{heading}</h1>");
                    if (!string.IsNullOrWhiteSpace(block.Body))
                    {
                        sb.AppendLine($"      <p class=\"sub\" style=\"{(block.Variant == "centered" ? "margin-left:auto;margin-right:auto;" : string.Empty)}\">{body}</p>");
                    }
                    sb.AppendLine($"      <div class=\"actions\" style=\"justify-content: {(block.Variant == "centered" ? "center" : "flex-start")};\">");
                    if (!string.IsNullOrWhiteSpace(block.PrimaryCta))
                    {
                        sb.AppendLine($"        <a class=\"btn-main\"{ctaAnimAttr} href=\"#\">{cta1}</a>");
                    }
                    if (!string.IsNullOrWhiteSpace(block.SecondaryCta))
                    {
                        sb.AppendLine($"        <a class=\"btn-alt\"{ctaAnimAttr} href=\"#\">{cta2}</a>");
                    }
                    sb.AppendLine("      </div>");
                    sb.AppendLine("    </section>");
                    break;

                case "cta":
                    var accentBg = block.Variant == "accent";
                    sb.AppendLine($"    <section{animAttr} class=\"card\" style=\"margin-top: 22px; background: {(accentBg ? "var(--ui-primary)" : "var(--ui-surface)")}; color: {(accentBg ? "var(--ui-bg)" : "var(--ui-text)")}; display:flex; flex-wrap:wrap; justify-content:space-between; align-items:center; gap:16px;\">");
                    sb.AppendLine("      <div>");
                    if (!string.IsNullOrWhiteSpace(block.Eyebrow))
                    {
                        sb.AppendLine($"        <div style=\"color: var(--ui-accent); font-size: 12px; font-weight: 700; text-transform: uppercase;\">{eyebrow}</div>");
                    }
                    sb.AppendLine($"        <h2{headingAnimAttr} style=\"margin:4px 0 6px; font-family: var(--ui-font-display);\">{heading}</h2>");
                    if (!string.IsNullOrWhiteSpace(block.Body))
                    {
                        sb.AppendLine($"        <p style=\"margin:0; opacity:.85;\">{body}</p>");
                    }
                    sb.AppendLine("      </div>");
                    if (!string.IsNullOrWhiteSpace(block.PrimaryCta) || !string.IsNullOrWhiteSpace(block.SecondaryCta))
                    {
                        sb.AppendLine("      <div class=\"actions\" style=\"margin-bottom:0;\">");
                        if (!string.IsNullOrWhiteSpace(block.PrimaryCta))
                        {
                            sb.AppendLine($"        <a class=\"btn-accent\"{ctaAnimAttr} href=\"#\">{cta1}</a>");
                        }
                        if (!string.IsNullOrWhiteSpace(block.SecondaryCta))
                        {
                            sb.AppendLine($"        <a class=\"btn-alt\"{ctaAnimAttr} href=\"#\">{cta2}</a>");
                        }
                        sb.AppendLine("      </div>");
                    }
                    sb.AppendLine("    </section>");
                    break;

                case "footer":
                    sb.AppendLine($"    <footer class=\"topbar\"{animAttr} style=\"margin-top: 28px; padding-top: 16px; border-top: 1px solid rgba(127,127,127,0.18); border-bottom: 0;\">");
                    sb.AppendLine($"      <span><strong{headingAnimAttr}>{heading}</strong> <span class=\"muted\">{body}</span></span>");
                    sb.Append("      <span style=\"display:flex;gap:12px;\">");
                    foreach (var it in block.Items)
                    {
                        var itemAnimAttr = it.AnimationKey != "none" ? $" data-anim=\"{it.AnimationKey}\"" : string.Empty;
                        sb.Append($"<a class=\"muted\"{itemAnimAttr} style=\"text-decoration:none;display:inline-block;\" href=\"#\">{WebUtility.HtmlEncode(it.Title)}</a>");
                    }
                    sb.AppendLine("</span>");
                    sb.AppendLine("    </footer>");
                    break;

                default:
                    sb.AppendLine($"    <section{animAttr} style=\"margin-top: 22px;\">");
                    if (!string.IsNullOrWhiteSpace(block.Eyebrow))
                    {
                        sb.AppendLine($"      <p style=\"color: var(--ui-accent); font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: .08em; margin: 0 0 6px;\">{eyebrow}</p>");
                    }
                    if (!string.IsNullOrWhiteSpace(block.Heading))
                    {
                        sb.AppendLine($"      <h2{headingAnimAttr} style=\"font-family: var(--ui-font-display); margin: 0 0 12px;\">{heading}</h2>");
                    }
                    if (!string.IsNullOrWhiteSpace(block.Body))
                    {
                        sb.AppendLine($"      <p class=\"muted\" style=\"margin: 0 0 12px;\">{body}</p>");
                    }
                    sb.AppendLine("      <div class=\"grid-3\">");
                    foreach (var it in block.Items)
                    {
                        var itemAnimAttr = it.AnimationKey != "none" ? $" data-anim=\"{it.AnimationKey}\"" : string.Empty;
                        sb.AppendLine($"        <div class=\"card\"{itemAnimAttr}>");
                        sb.AppendLine($"          <div class=\"muted\">{WebUtility.HtmlEncode(it.Title)}</div>");
                        if (!string.IsNullOrWhiteSpace(it.Value))
                        {
                            sb.AppendLine($"          <div class=\"num\">{WebUtility.HtmlEncode(it.Value)}</div>");
                        }
                        if (!string.IsNullOrWhiteSpace(it.Subtitle))
                        {
                            sb.AppendLine($"          <p class=\"muted\" style=\"margin-top:6px;\">{WebUtility.HtmlEncode(it.Subtitle)}</p>");
                        }
                        sb.AppendLine("        </div>");
                    }
                    sb.AppendLine("      </div>");
                    if (!string.IsNullOrWhiteSpace(block.PrimaryCta))
                    {
                        sb.AppendLine($"      <div class=\"actions\" style=\"margin-top:14px;\"><a class=\"btn-main\"{ctaAnimAttr} href=\"#\">{cta1}</a></div>");
                    }
                    sb.AppendLine("    </section>");
                    break;
            }
        }
    }

    [GeneratedRegex("^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$")]
    private static partial Regex HexColorRegex();

    [GeneratedRegex("[^a-z0-9\\-_]+")]
    private static partial Regex NonFileNameCharsRegex();
}
