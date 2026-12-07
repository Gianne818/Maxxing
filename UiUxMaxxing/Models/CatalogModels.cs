using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace UiUxMaxxing.Models;

public sealed class DesignConfig
{
    [JsonPropertyName("brandName")]
    public string BrandName { get; set; } = string.Empty;

    [JsonPropertyName("headline")]
    public string Headline { get; set; } = string.Empty;

    [JsonPropertyName("subheadline")]
    public string Subheadline { get; set; } = string.Empty;

    [JsonPropertyName("primaryCta")]
    public string PrimaryCta { get; set; } = string.Empty;

    [JsonPropertyName("secondaryCta")]
    public string SecondaryCta { get; set; } = string.Empty;

    [JsonPropertyName("headingFont")]
    public string HeadingFont { get; set; } = "League Spartan";

    [JsonPropertyName("bodyFont")]
    public string BodyFont { get; set; } = "Figtree";

    [JsonPropertyName("bgHex")]
    public string BgHex { get; set; } = "#E8E8E3";

    [JsonPropertyName("surfaceHex")]
    public string SurfaceHex { get; set; } = "#DCDCD6";

    [JsonPropertyName("primaryHex")]
    public string PrimaryHex { get; set; } = "#181715";

    [JsonPropertyName("accentHex")]
    public string AccentHex { get; set; } = "#BFB21A";

    [JsonPropertyName("textHex")]
    public string TextHex { get; set; } = "#181715";

    [JsonPropertyName("mutedHex")]
    public string MutedHex { get; set; } = "#43423D";

    [JsonPropertyName("radiusPx")]
    public int RadiusPx { get; set; } = 4;

    [JsonPropertyName("themeMode")]
    public string ThemeMode { get; set; } = "light";

    [JsonPropertyName("imagePath")]
    public string? ImagePath { get; set; }

    [JsonPropertyName("imageAlt")]
    public string? ImageAlt { get; set; }

    [JsonPropertyName("animationKey")]
    public string AnimationKey { get; set; } = "none";

    [JsonPropertyName("headingAnimationKey")]
    public string HeadingAnimationKey { get; set; } = "none";

    [JsonPropertyName("ctaAnimationKey")]
    public string CtaAnimationKey { get; set; } = "none";

    [JsonPropertyName("blocks")]
    public List<EditorBlock> Blocks { get; set; } = [];
}

public sealed class EditorBlockItem
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("subtitle")]
    public string Subtitle { get; set; } = string.Empty;

    [JsonPropertyName("animationKey")]
    public string AnimationKey { get; set; } = "none";
}

public sealed class EditorBlock
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];

    [JsonPropertyName("type")]
    public string Type { get; set; } = "hero";

    [JsonPropertyName("variant")]
    public string Variant { get; set; } = "default";

    [JsonPropertyName("eyebrow")]
    public string Eyebrow { get; set; } = string.Empty;

    [JsonPropertyName("heading")]
    public string Heading { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;

    [JsonPropertyName("primaryCta")]
    public string PrimaryCta { get; set; } = string.Empty;

    [JsonPropertyName("secondaryCta")]
    public string SecondaryCta { get; set; } = string.Empty;

    [JsonPropertyName("animationKey")]
    public string AnimationKey { get; set; } = "none";

    [JsonPropertyName("headingAnimationKey")]
    public string HeadingAnimationKey { get; set; } = "none";

    [JsonPropertyName("ctaAnimationKey")]
    public string CtaAnimationKey { get; set; } = "none";

    [JsonPropertyName("items")]
    public List<EditorBlockItem> Items { get; set; } = [];
}

public sealed record EditorAnimationOption(
    string Key,
    string Title,
    string Group,
    string TriggerType,
    string Description,
    string CssSnippet);

public static class EditorMotionPresets
{
    public static IReadOnlyList<(string Key, string Label, string Hint)> All { get; } =
    [
        ("none", "None", "Static, no motion"),
        ("fade-rise", "Fade Rise", "Crisp ease-out entrance"),
        ("spring-lift", "Spring Lift", "Hover lift with spring settle"),
        ("shutter-reveal", "Shutter Reveal", "Clip-path vertical unveil"),
        ("stagger-cascade", "Stagger Cascade", "Sequential child reveal"),
        ("magnetic-cta", "Magnetic CTA", "Tactile hover & press detent"),
        ("tilt-hover", "3D Tilt Hover", "Subtle perspective tilt"),
        ("press-detent", "Press Detent", "Instant 0.97 press scale")
    ];

    public static string Normalize(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return "none";
        }

        var trimmed = key.Trim().ToLowerInvariant();
        if (trimmed == "none")
        {
            return "none";
        }

        // Preserve valid slug/demo keys from Supabase Core Motion or Dynamic Motion library
        var safe = new System.Text.StringBuilder(trimmed.Length);
        foreach (var ch in trimmed)
        {
            if (char.IsLetterOrDigit(ch) || ch == '-' || ch == '_')
            {
                safe.Append(ch);
            }
        }

        return safe.Length == 0 ? "none" : safe.ToString();
    }

    public static IReadOnlyList<EditorAnimationOption> BuildLibraryOptions(IReadOnlyList<AnimationRecord>? coreAnimations)
    {
        var list = new List<EditorAnimationOption>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (coreAnimations is not null)
        {
            foreach (var anim in coreAnimations)
            {
                var key = Normalize(anim.DemoKey);
                if (key == "none" || !seen.Add(key))
                {
                    continue;
                }

                list.Add(new EditorAnimationOption(
                    Key: key,
                    Title: anim.Title,
                    Group: "Core Motion",
                    TriggerType: anim.TriggerType,
                    Description: anim.Description,
                    CssSnippet: anim.CssSnippet));
            }
        }

        foreach (var dyn in DynamicMotionCatalog.All)
        {
            var key = Normalize(dyn.DemoKey);
            if (key == "none" || !seen.Add(key))
            {
                continue;
            }

            list.Add(new EditorAnimationOption(
                Key: key,
                Title: dyn.Title,
                Group: "Dynamic Motion",
                TriggerType: dyn.TriggerType,
                Description: dyn.Description,
                CssSnippet: dyn.CssSnippet));
        }

        return list;
    }

    public static EditorAnimationOption? FindOption(string? key, IReadOnlyList<AnimationRecord>? coreAnimations = null)
    {
        var normalized = Normalize(key);
        if (normalized == "none")
        {
            return null;
        }

        var fromLib = BuildLibraryOptions(coreAnimations)
            .FirstOrDefault(o => string.Equals(o.Key, normalized, StringComparison.OrdinalIgnoreCase));
        if (fromLib is not null)
        {
            return fromLib;
        }

        var preset = All.FirstOrDefault(p => string.Equals(p.Key, normalized, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(preset.Key))
        {
            return new EditorAnimationOption(
                Key: preset.Key,
                Title: preset.Label,
                Group: "Core Motion",
                TriggerType: "hover",
                Description: preset.Hint,
                CssSnippet: string.Empty);
        }

        return new EditorAnimationOption(
            Key: normalized,
            Title: normalized,
            Group: "Library Motion",
            TriggerType: "hover",
            Description: $"Library motion `{normalized}`",
            CssSnippet: string.Empty);
    }

    public static string GetLabel(string? key, IReadOnlyList<AnimationRecord>? coreAnimations = null) =>
        FindOption(key, coreAnimations)?.Title ?? "None";
}

public static class EditorBlockFactory
{
    public static IReadOnlyList<(string Type, string Label, string Hint)> Palette { get; } =
    [
        ("navbar", "Navbar", "Brand + nav links"),
        ("hero", "Hero", "Headline + CTAs"),
        ("stats", "Stats / KPI", "3 metric cards"),
        ("bento", "Feature Bento", "Grid highlights"),
        ("pricing", "Pricing", "Tier comparison"),
        ("testimonials", "Testimonials", "Customer quotes"),
        ("faq", "FAQ", "Q&A stack"),
        ("cta", "CTA Banner", "Closing action"),
        ("footer", "Footer", "Links + copyright")
    ];

    public static EditorBlock Create(string type) => type.ToLowerInvariant() switch
    {
        "navbar" => new EditorBlock
        {
            Type = "navbar",
            Heading = "Atelier Studio",
            PrimaryCta = "Get started",
            Items =
            [
                new() { Title = "Product" },
                new() { Title = "Pricing" },
                new() { Title = "Docs" }
            ]
        },
        "stats" => new EditorBlock
        {
            Type = "stats",
            Eyebrow = "Performance",
            Heading = "Operational telemetry",
            Items =
            [
                new() { Title = "Monthly Revenue", Value = "$48,920", Subtitle = "+14.2% vs last cycle" },
                new() { Title = "Active Teams", Value = "1,420", Subtitle = "Across 34 regions" },
                new() { Title = "Net Retention", Value = "98.4%", Subtitle = "Rolling 90-day" }
            ]
        },
        "bento" => new EditorBlock
        {
            Type = "bento",
            Eyebrow = "Capabilities",
            Heading = "Everything wired to shared tokens",
            Items =
            [
                new() { Title = "Live Token Engine", Value = "CSS + TSX", Subtitle = "Zero-runtime variable updates across light and dark modes." },
                new() { Title = "Contrast Guard", Value = "WCAG AAA", Subtitle = "Automatic ratio verification on every surface pair." },
                new() { Title = "Spring Physics", Value = "60fps", Subtitle = "GPU-composited motion with reduced-motion fallback." }
            ]
        },
        "pricing" => new EditorBlock
        {
            Type = "pricing",
            Eyebrow = "Plans",
            Heading = "Predictable licensing",
            PrimaryCta = "Choose Studio",
            Items =
            [
                new() { Title = "Solo", Value = "$0", Subtitle = "3 boards · Local export" },
                new() { Title = "Studio", Value = "$19", Subtitle = "Unlimited remixes · Team sync" },
                new() { Title = "Agency", Value = "$49", Subtitle = "Shared libraries · Priority support" }
            ]
        },
        "testimonials" => new EditorBlock
        {
            Type = "testimonials",
            Eyebrow = "Proof",
            Heading = "Trusted by product teams",
            Items =
            [
                new() { Title = "Maya Lin", Value = "Staff Designer, Relay", Subtitle = "Cut design-to-TSX handoff from two days to twenty minutes." },
                new() { Title = "Jonas Weber", Value = "Frontend Lead, Northwind", Subtitle = "Every exported token matches our production CSS variables cleanly." }
            ]
        },
        "faq" => new EditorBlock
        {
            Type = "faq",
            Eyebrow = "Questions",
            Heading = "Before you ship",
            Items =
            [
                new() { Title = "Can I export framework-agnostic TypeScript?", Subtitle = "Yes — every page exports HTML+CSS, React TSX, vanilla TypeScript, and an AI prompt." },
                new() { Title = "Are saved compositions stored per account?", Subtitle = "Yes — remixes save directly to your Supabase workspace." }
            ]
        },
        "cta" => new EditorBlock
        {
            Type = "cta",
            Variant = "accent",
            Eyebrow = "Ready to ship",
            Heading = "Start with calibrated tokens today",
            Body = "Export clean HTML, typed React components, or an AI-ready spec in one click.",
            PrimaryCta = "Launch workspace",
            SecondaryCta = "Inspect code"
        },
        "footer" => new EditorBlock
        {
            Type = "footer",
            Heading = "Atelier Studio",
            Body = "© 2026 UI/UX Maxxing · Built with calibrated tokens",
            Items =
            [
                new() { Title = "Privacy" },
                new() { Title = "Terms" },
                new() { Title = "Status" }
            ]
        },
        _ => new EditorBlock
        {
            Type = "hero",
            Eyebrow = "Design System",
            Heading = "Interface architecture built to remix",
            Body = "Compose responsive sections, swap typography and harmonious palettes live, and export production code.",
            PrimaryCta = "Start building",
            SecondaryCta = "Browse catalog"
        }
    };

    public static List<EditorBlock> CreatePreset(string presetKey, DesignConfig current)
    {
        if (presetKey == "analytics-overview")
        {
            return
            [
                Create("navbar"),
                Create("hero"),
                Create("stats"),
                Create("bento"),
                Create("footer")
            ];
        }

        if (presetKey == "portfolio-showcase")
        {
            return
            [
                Create("navbar"),
                Create("hero"),
                Create("bento"),
                Create("testimonials"),
                Create("cta"),
                Create("footer")
            ];
        }

        if (presetKey == "from-current")
        {
            var nav = Create("navbar");
            if (!string.IsNullOrWhiteSpace(current.BrandName))
            {
                nav.Heading = current.BrandName;
            }
            if (!string.IsNullOrWhiteSpace(current.PrimaryCta))
            {
                nav.PrimaryCta = current.PrimaryCta;
            }

            var hero = Create("hero");
            hero.Eyebrow = string.IsNullOrWhiteSpace(current.BrandName) ? "Specimen" : current.BrandName;
            if (!string.IsNullOrWhiteSpace(current.Headline))
            {
                hero.Heading = current.Headline;
            }
            if (!string.IsNullOrWhiteSpace(current.Subheadline))
            {
                hero.Body = current.Subheadline;
            }
            if (!string.IsNullOrWhiteSpace(current.PrimaryCta))
            {
                hero.PrimaryCta = current.PrimaryCta;
            }
            if (!string.IsNullOrWhiteSpace(current.SecondaryCta))
            {
                hero.SecondaryCta = current.SecondaryCta;
            }

            var footer = Create("footer");
            if (!string.IsNullOrWhiteSpace(current.BrandName))
            {
                footer.Heading = current.BrandName;
            }

            return
            [
                nav,
                hero,
                Create("stats"),
                Create("cta"),
                footer
            ];
        }

        return
        [
            Create("navbar"),
            Create("hero"),
            Create("stats"),
            Create("bento"),
            Create("pricing"),
            Create("cta"),
            Create("footer")
        ];
    }
}

[Table("designs")]
public sealed class DesignRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("slug")]
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [Column("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [Column("template_key")]
    [JsonPropertyName("template_key")]
    public string TemplateKey { get; set; } = string.Empty;

    [Column("platform")]
    [JsonPropertyName("platform")]
    public string Platform { get; set; } = "website";

    [Column("screen_type")]
    [JsonPropertyName("screen_type")]
    public string ScreenType { get; set; } = "landing";

    [Column("theme")]
    [JsonPropertyName("theme")]
    public string Theme { get; set; } = "light";

    [Column("primary_color_tag")]
    [JsonPropertyName("primary_color_tag")]
    public string PrimaryColorTag { get; set; } = string.Empty;

    [Column("fonts_used")]
    [JsonPropertyName("fonts_used")]
    public List<string> FontsUsed { get; set; } = [];

    [Column("default_config")]
    [JsonPropertyName("default_config")]
    public DesignConfig DefaultConfig { get; set; } = new();

    [Column("drop_week")]
    [JsonPropertyName("drop_week")]
    public string? DropWeek { get; set; }

    [Column("is_weekly_drop")]
    [JsonPropertyName("is_weekly_drop")]
    public bool IsWeeklyDrop { get; set; }

    [Column("published_at")]
    [JsonPropertyName("published_at")]
    public DateTimeOffset PublishedAt { get; set; }

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("fonts")]
public sealed class FontRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [Column("family")]
    [JsonPropertyName("family")]
    public string Family { get; set; } = string.Empty;

    [Column("category")]
    [JsonPropertyName("category")]
    public string Category { get; set; } = "sans";

    [Column("weights")]
    [JsonPropertyName("weights")]
    public List<int> Weights { get; set; } = [];

    [Column("google_fonts_url")]
    [JsonPropertyName("google_fonts_url")]
    public string GoogleFontsUrl { get; set; } = string.Empty;

    [Column("sample_text")]
    [JsonPropertyName("sample_text")]
    public string SampleText { get; set; } = string.Empty;

    [Column("pairing_notes")]
    [JsonPropertyName("pairing_notes")]
    public string PairingNotes { get; set; } = string.Empty;

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("animations")]
public sealed class AnimationRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("slug")]
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [Column("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Column("description")]
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [Column("platform")]
    [JsonPropertyName("platform")]
    public string Platform { get; set; } = "web";

    [Column("category")]
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [Column("demo_key")]
    [JsonPropertyName("demo_key")]
    public string DemoKey { get; set; } = string.Empty;

    [Column("css_snippet")]
    [JsonPropertyName("css_snippet")]
    public string CssSnippet { get; set; } = string.Empty;

    [Column("trigger_type")]
    [JsonPropertyName("trigger_type")]
    public string TriggerType { get; set; } = "hover";

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("color_palettes")]
public sealed class ColorPaletteRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [Column("mood")]
    [JsonPropertyName("mood")]
    public string Mood { get; set; } = string.Empty;

    [Column("theme")]
    [JsonPropertyName("theme")]
    public string Theme { get; set; } = "light";

    [Column("bg_hex")]
    [JsonPropertyName("bg_hex")]
    public string BgHex { get; set; } = "#E8E8E3";

    [Column("surface_hex")]
    [JsonPropertyName("surface_hex")]
    public string SurfaceHex { get; set; } = "#DCDCD6";

    [Column("primary_hex")]
    [JsonPropertyName("primary_hex")]
    public string PrimaryHex { get; set; } = "#181715";

    [Column("accent_hex")]
    [JsonPropertyName("accent_hex")]
    public string AccentHex { get; set; } = "#BFB21A";

    [Column("text_hex")]
    [JsonPropertyName("text_hex")]
    public string TextHex { get; set; } = "#181715";

    [Column("muted_hex")]
    [JsonPropertyName("muted_hex")]
    public string MutedHex { get; set; } = "#43423D";

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("inspiration_links")]
public sealed class InspirationLinkRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Column("url")]
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [Column("description")]
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [Column("category")]
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [Column("tags")]
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}
