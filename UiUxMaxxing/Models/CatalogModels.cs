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
