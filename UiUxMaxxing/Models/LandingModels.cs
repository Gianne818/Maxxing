namespace UiUxMaxxing.Models;

public sealed class SupabaseOptions
{
    public string Url { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;

    public string NormalizedUrl => NormalizeBaseUrl(Url);

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(NormalizedUrl)
        && !string.IsNullOrWhiteSpace(PublishableKey);

    public static string NormalizeBaseUrl(string? rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl))
        {
            return string.Empty;
        }

        var trimmed = rawUrl.Trim().TrimEnd('/');
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
        {
            return uri.GetLeftPart(UriPartial.Authority);
        }

        return trimmed;
    }
}

public sealed record DesignSpecimen(
    string Key,
    string Title,
    string Platform,
    string ScreenType,
    string Theme,
    string ColorTag,
    string DefaultBrand,
    string DefaultHeadline,
    string DefaultSubheadline,
    string PrimaryCta,
    string SecondaryCta,
    string ImagePath,
    string ImageAlt,
    string DefaultFontKey,
    string DefaultPaletteKey,
    bool IsWeeklyDrop,
    string DropWeek
);

public sealed record FontSpecimen(
    string Key,
    string Name,
    string FamilyCss,
    string Category,
    string WeightsLabel,
    string GoogleFontsUrl,
    string SampleLine,
    string PairingNote
);

public sealed record PaletteSpecimen(
    string Key,
    string Name,
    string Mood,
    string ThemeMode,
    string BgHex,
    string SurfaceHex,
    string PrimaryHex,
    string AccentHex,
    string TextHex,
    string MutedHex,
    string ContrastRatioLabel
);

public sealed record MotionSample(
    string Key,
    string Title,
    string Platform,
    string Category,
    string Description,
    string CssSnippet
);

public sealed record DirectoryResource(
    string Title,
    string Url,
    string Category,
    string Note
);

public sealed record CapabilitySwitchItem(
    string Key,
    string Sentence,
    string Consequence,
    string ActiveBgHex,
    string ActiveInkHex,
    bool InitialOn
);

public sealed class WorkbenchState
{
    public string DesignKey { get; set; } = "saas-editorial";
    public string FontKey { get; set; } = "league-spartan";
    public string PaletteKey { get; set; } = "newsprint-brass";
    public string BrandName { get; set; } = "Atelier Studio";
    public string Headline { get; set; } = "Build interfaces people remember.";
    public string Subheadline { get; set; } = "Curated components, tested typography, and exportable palettes ready to ship.";
    public string PrimaryCta { get; set; } = "Start trial";
    public int RadiusPx { get; set; } = 4;
}
