using System.Net;
using System.Text;
using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

public sealed class LandingSpecimenService
{
    public IReadOnlyList<DesignSpecimen> Designs { get; } =
    [
        new(
            Key: "saas-editorial",
            Title: "Atelier Editorial Hero",
            Platform: "Website",
            ScreenType: "Landing",
            Theme: "Light",
            ColorTag: "Brass",
            DefaultBrand: "Atelier Form",
            DefaultHeadline: "Design systems without the guesswork.",
            DefaultSubheadline: "Inspect live type scales, color pairs, and interactive screens before opening Figma.",
            PrimaryCta: "Explore catalog",
            SecondaryCta: "View specs",
            ImagePath: "images/arch-887.jpg",
            ImageAlt: "White modernist apartment block facade with repeating balconies",
            DefaultFontKey: "league-spartan",
            DefaultPaletteKey: "newsprint-brass",
            IsWeeklyDrop: true,
            DropWeek: "2026-W48"
        ),
        new(
            Key: "analytics-ledger",
            Title: "Achromatic Revenue Ledger",
            Platform: "Website",
            ScreenType: "Dashboard",
            Theme: "Light",
            ColorTag: "Cobalt",
            DefaultBrand: "Kinetix Ledger",
            DefaultHeadline: "Monthly product telemetry",
            DefaultSubheadline: "Real settlement volume and design token adoption across 14 active builds.",
            PrimaryCta: "Export report",
            SecondaryCta: "Filter range",
            ImagePath: "images/arch-1081.jpg",
            ImageAlt: "Stepped white modern building corner rising into pale sky",
            DefaultFontKey: "space-grotesk",
            DefaultPaletteKey: "cobalt-ledger",
            IsWeeklyDrop: true,
            DropWeek: "2026-W48"
        ),
        new(
            Key: "mobile-wallet",
            Title: "Nordic Pocket Wallet",
            Platform: "Mobile",
            ScreenType: "Dashboard",
            Theme: "Dark",
            ColorTag: "Sage",
            DefaultBrand: "Vesper Pay",
            DefaultHeadline: "Everything in one balance",
            DefaultSubheadline: "Instant transfers, scheduled vaults, and transparent exchange rates.",
            PrimaryCta: "Send transfer",
            SecondaryCta: "Card limits",
            ImagePath: "images/arch-620.jpg",
            ImageAlt: "White arched bridge spanning grey water",
            DefaultFontKey: "fraunces",
            DefaultPaletteKey: "obsidian-studio",
            IsWeeklyDrop: true,
            DropWeek: "2026-W48"
        )
    ];

    public IReadOnlyList<FontSpecimen> Fonts { get; } =
    [
        new(
            Key: "league-spartan",
            Name: "League Spartan",
            FamilyCss: "'League Spartan', sans-serif",
            Category: "Display",
            WeightsLabel: "700",
            GoogleFontsUrl: "https://fonts.googleapis.com/css2?family=League+Spartan:wght@700&display=swap",
            SampleLine: "Crafted grids and crisp hierarchy",
            PairingNote: "Pair with Figtree 400 for product interfaces"
        ),
        new(
            Key: "instrument-serif",
            Name: "Instrument Serif",
            FamilyCss: "'Instrument Serif', Georgia, serif",
            Category: "Serif",
            WeightsLabel: "400",
            GoogleFontsUrl: "https://fonts.googleapis.com/css2?family=Instrument+Serif:ital@0;1&display=swap",
            SampleLine: "Quiet authority for editorial heroes",
            PairingNote: "Pair with Figtree 500 for navigation"
        ),
        new(
            Key: "space-grotesk",
            Name: "Space Grotesk",
            FamilyCss: "'Space Grotesk', sans-serif",
            Category: "Sans",
            WeightsLabel: "500 · 700",
            GoogleFontsUrl: "https://fonts.googleapis.com/css2?family=Space+Grotesk:wght@500;700&display=swap",
            SampleLine: "Technical precision for data tools",
            PairingNote: "Strong tabular figures in dashboards"
        ),
        new(
            Key: "fraunces",
            Name: "Fraunces",
            FamilyCss: "'Fraunces', Georgia, serif",
            Category: "Display",
            WeightsLabel: "600 · 700",
            GoogleFontsUrl: "https://fonts.googleapis.com/css2?family=Fraunces:opsz,wght@9..144,600;9..144,700&display=swap",
            SampleLine: "Warm soft serifs with optical character",
            PairingNote: "Suited to consumer brands and portfolios"
        )
    ];

    public IReadOnlyList<PaletteSpecimen> Palettes { get; } =
    [
        new(
            Key: "newsprint-brass",
            Name: "Newsprint & Brass",
            Mood: "Editorial",
            ThemeMode: "light",
            BgHex: "#E8E8E3",
            SurfaceHex: "#DCDCD6",
            PrimaryHex: "#181715",
            AccentHex: "#BFB21A",
            TextHex: "#181715",
            MutedHex: "#43423D",
            ContrastRatioLabel: "14.2:1"
        ),
        new(
            Key: "cobalt-ledger",
            Name: "Cobalt Ledger",
            Mood: "Technical",
            ThemeMode: "light",
            BgHex: "#F4F6FA",
            SurfaceHex: "#E6EAF2",
            PrimaryHex: "#1D5FBF",
            AccentHex: "#0F172A",
            TextHex: "#0F172A",
            MutedHex: "#475569",
            ContrastRatioLabel: "15.8:1"
        ),
        new(
            Key: "botanical-sage",
            Name: "Botanical Sage",
            Mood: "Minimal",
            ThemeMode: "light",
            BgHex: "#F2F5F2",
            SurfaceHex: "#E2E8E2",
            PrimaryHex: "#1F3A2E",
            AccentHex: "#B56A36",
            TextHex: "#16241D",
            MutedHex: "#516158",
            ContrastRatioLabel: "13.6:1"
        ),
        new(
            Key: "obsidian-studio",
            Name: "Obsidian Studio",
            Mood: "Dark",
            ThemeMode: "dark",
            BgHex: "#141413",
            SurfaceHex: "#20201D",
            PrimaryHex: "#F1EFEA",
            AccentHex: "#D4C63B",
            TextHex: "#F1EFEA",
            MutedHex: "#A3A198",
            ContrastRatioLabel: "15.1:1"
        )
    ];

    public IReadOnlyList<MotionSample> Animations { get; } =
    [
        new(
            Key: "spring-card-lift",
            Title: "Spring card lift",
            Platform: "Web",
            Category: "Micro-interaction",
            Description: "Critically damped spring elevation on pointer press and release.",
            CssSnippet: ".card { transition: transform 180ms cubic-bezier(0.22, 1, 0.36, 1); }\n.card:active { transform: scale(0.97); }"
        ),
        new(
            Key: "shutter-clip",
            Title: "Baseline shutter wipe",
            Platform: "Web",
            Category: "Transition",
            Description: "GPU-composited clip-path inset reveal without layout reflow.",
            CssSnippet: ".shutter { clip-path: inset(0 0 100% 0); transition: clip-path 600ms cubic-bezier(0.76, 0, 0.24, 1); }\n.shutter.open { clip-path: inset(0); }"
        ),
        new(
            Key: "pill-tab-glide",
            Title: "Sliding indicator pill",
            Platform: "App",
            Category: "Navigation",
            Description: "Spring-driven active indicator that stays interruptible mid-tap.",
            CssSnippet: "animate(indicator, { x: targetX }, { type: 'spring', bounce: 0.15, duration: 0.35 });"
        ),
        new(
            Key: "toast-stack",
            Title: "Bottom-up toast settle",
            Platform: "App",
            Category: "Feedback",
            Description: "Origin-aware percentage translate with fast exit easing.",
            CssSnippet: ".toast { transform: translateY(0); transition: transform 240ms cubic-bezier(0.22, 1, 0.36, 1); }\n@starting-style { .toast { transform: translateY(100%); opacity: 0; } }"
        )
    ];

    public IReadOnlyList<DirectoryResource> DesignSites { get; } =
    [
        new("Mobbin", "https://mobbin.com", "Mobile & Web Flows", "Indexed real iOS, Android, and web product screens by flow and pattern."),
        new("Awwwards", "https://www.awwwards.com", "Editorial & Motion", "Daily curated sites scored on design craft, usability, and interactive polish."),
        new("Godly", "https://godly.website", "Web Inspiration", "High-contrast marketing pages filtered by typography, motion, and stack."),
        new("Refero", "https://refero.design", "Product UI", "Browsable web application screens organized by UI components and states."),
        new("SiteInspire", "https://www.siteinspire.com", "Clean Layouts", "Restrained editorial and studio websites indexed by subject and grid."),
        new("Lapa Ninja", "https://www.lapa.ninja", "Landing Pages", "Full-page landing screenshots categorized by product sector and palette.")
    ];

    public IReadOnlyList<CapabilitySwitchItem> CapabilitySwitches { get; } =
    [
        new(
            Key: "design-inspect",
            Sentence: "Inspect real UI screens",
            Consequence: "Every screen lists exact Google Fonts, 6 color tokens, platform, and screen category.",
            ActiveBgHex: "#BFB21A",
            ActiveInkHex: "#181715",
            InitialOn: true
        ),
        new(
            Key: "font-tester",
            Sentence: "Sample live Google Fonts",
            Consequence: "Type your own headline once and compare 16 display, serif, and sans pairings side by side.",
            ActiveBgHex: "#181715",
            ActiveInkHex: "#E8E8E3",
            InitialOn: true
        ),
        new(
            Key: "motion-demos",
            Sentence: "Replay web & app motion",
            Consequence: "Preview spring physics, clip wipes, and tab glides at 0.5x or 1x speed before copying code.",
            ActiveBgHex: "#DCDCD6",
            ActiveInkHex: "#181715",
            InitialOn: false
        ),
        new(
            Key: "live-remix",
            Sentence: "Export HTML or PNG",
            Consequence: "Swap designs, fonts, palettes, and copy live, then download production CSS tokens or a 2x PNG.",
            ActiveBgHex: "#1D5FBF",
            ActiveInkHex: "#F4F6FA",
            InitialOn: false
        ),
        new(
            Key: "dashboard-import",
            Sentence: "Save boards & pictures",
            Consequence: "Organize designs into custom boards and extract matching hex swatches from uploaded screenshots.",
            ActiveBgHex: "#1F3A2E",
            ActiveInkHex: "#F2F5F2",
            InitialOn: false
        )
    ];

    public DesignSpecimen GetDesign(string key) =>
        Designs.FirstOrDefault(d => d.Key == key) ?? Designs[0];

    public FontSpecimen GetFont(string key) =>
        Fonts.FirstOrDefault(f => f.Key == key) ?? Fonts[0];

    public PaletteSpecimen GetPalette(string key) =>
        Palettes.FirstOrDefault(p => p.Key == key) ?? Palettes[0];

    public string BuildCssTokensSnippet(WorkbenchState state)
    {
        var font = GetFont(state.FontKey);
        var palette = GetPalette(state.PaletteKey);
        return $@":root {{
  --ui-bg: {palette.BgHex};
  --ui-surface: {palette.SurfaceHex};
  --ui-primary: {palette.PrimaryHex};
  --ui-accent: {palette.AccentHex};
  --ui-text: {palette.TextHex};
  --ui-muted: {palette.MutedHex};
  --ui-radius: {state.RadiusPx}px;
  --ui-font-display: {font.FamilyCss};
  --ui-font-body: 'Figtree', sans-serif;
}}";
    }

    public string BuildStandaloneHtml(WorkbenchState state)
    {
        var design = GetDesign(state.DesignKey);
        var font = GetFont(state.FontKey);
        var palette = GetPalette(state.PaletteKey);
        var css = BuildCssTokensSnippet(state);

        var brand = WebUtility.HtmlEncode(state.BrandName);
        var headline = WebUtility.HtmlEncode(state.Headline);
        var subheadline = WebUtility.HtmlEncode(state.Subheadline);
        var cta = WebUtility.HtmlEncode(state.PrimaryCta);
        var title = WebUtility.HtmlEncode($"{state.BrandName} — {design.Title}");

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\">");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        sb.AppendLine($"  <title>{title}</title>");
        sb.AppendLine($"  <link rel=\"stylesheet\" href=\"{WebUtility.HtmlEncode(font.GoogleFontsUrl)}\">");
        sb.AppendLine("  <link rel=\"stylesheet\" href=\"https://fonts.googleapis.com/css2?family=Figtree:wght@400;500;600&display=swap\">");
        sb.AppendLine("  <style>");
        sb.AppendLine(css);
        sb.AppendLine("    * { box-sizing: border-box; }");
        sb.AppendLine("    body { margin: 0; font-family: var(--ui-font-body); background: var(--ui-bg); color: var(--ui-text); padding: 48px 24px; }");
        sb.AppendLine("    .shell { max-width: 960px; margin: 0 auto; background: var(--ui-surface); border-radius: var(--ui-radius); padding: 48px; }");
        sb.AppendLine("    .brand { font-weight: 600; font-size: 14px; color: var(--ui-muted); margin-bottom: 24px; }");
        sb.AppendLine("    h1 { font-family: var(--ui-font-display); font-size: clamp(2.25rem, 5vw, 3.75rem); line-height: 1.02; letter-spacing: -0.03em; margin: 0 0 16px; }");
        sb.AppendLine("    p { font-size: 18px; line-height: 1.5; color: var(--ui-muted); max-width: 54ch; margin: 0 0 32px; }");
        sb.AppendLine("    .cta { display: inline-block; background: var(--ui-primary); color: var(--ui-bg); text-decoration: none; font-weight: 600; padding: 14px 24px; border-radius: var(--ui-radius); }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <main class=\"shell\">");
        sb.AppendLine($"    <div class=\"brand\">{brand}</div>");
        sb.AppendLine($"    <h1>{headline}</h1>");
        sb.AppendLine($"    <p>{subheadline}</p>");
        sb.AppendLine($"    <a class=\"cta\" href=\"#\">{cta}</a>");
        sb.AppendLine("  </main>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
