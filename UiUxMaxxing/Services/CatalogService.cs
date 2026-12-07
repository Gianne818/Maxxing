using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

/// <summary>
/// Fetches and caches public curated catalogs (Designs, Fonts, Animations,
/// Color Palettes, Inspiration Websites) from Supabase PostgREST.
/// </summary>
public sealed class CatalogService
{
    private readonly SupabaseClientFactory _clientFactory;
    private readonly ILogger<CatalogService> _logger;

    private IReadOnlyList<DesignRecord>? _designs;
    private IReadOnlyList<FontRecord>? _fonts;
    private IReadOnlyList<AnimationRecord>? _animations;
    private IReadOnlyList<ColorPaletteRecord>? _palettes;
    private IReadOnlyList<InspirationLinkRecord>? _links;

    public string? LastError { get; private set; }

    public CatalogService(SupabaseClientFactory clientFactory, ILogger<CatalogService> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public void InvalidateCache()
    {
        _designs = null;
        _fonts = null;
        _animations = null;
        _palettes = null;
        _links = null;
    }

    public async Task<IReadOnlyList<DesignRecord>> GetDesignsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _designs is not null)
        {
            return _designs;
        }

        LastError = null;
        try
        {
            var client = await _clientFactory.GetClientAsync();
            var response = await client.From<DesignRecord>().Get();
            _designs = response.Models
                .OrderByDescending(d => d.PublishedAt)
                .ThenBy(d => d.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load designs from Supabase.");
            LastError = "Unable to load data from Supabase. Please check your connection and try again.";
            return _designs ?? [];
        }

        return _designs;
    }

    public async Task<DesignRecord?> GetDesignByIdAsync(Guid id)
    {
        var all = await GetDesignsAsync();
        return all.FirstOrDefault(d => d.Id == id);
    }

    public async Task<IReadOnlyList<FontRecord>> GetFontsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _fonts is not null)
        {
            return _fonts;
        }

        LastError = null;
        try
        {
            var client = await _clientFactory.GetClientAsync();
            var response = await client.From<FontRecord>().Get();
            _fonts = response.Models
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load fonts from Supabase.");
            LastError = "Unable to load data from Supabase. Please check your connection and try again.";
            return _fonts ?? [];
        }

        return _fonts;
    }

    public async Task<IReadOnlyList<AnimationRecord>> GetAnimationsAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _animations is not null)
        {
            return _animations;
        }

        LastError = null;
        try
        {
            var client = await _clientFactory.GetClientAsync();
            var response = await client.From<AnimationRecord>().Get();
            _animations = response.Models
                .OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load animations from Supabase.");
            LastError = "Unable to load data from Supabase. Please check your connection and try again.";
            return _animations ?? [];
        }

        return _animations;
    }

    public async Task<IReadOnlyList<ColorPaletteRecord>> GetPalettesAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _palettes is not null)
        {
            return _palettes;
        }

        LastError = null;
        try
        {
            var client = await _clientFactory.GetClientAsync();
            var response = await client.From<ColorPaletteRecord>().Get();
            _palettes = response.Models
                .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load palettes from Supabase.");
            LastError = "Unable to load data from Supabase. Please check your connection and try again.";
            return _palettes ?? [];
        }

        return _palettes;
    }

    public async Task<IReadOnlyList<InspirationLinkRecord>> GetInspirationLinksAsync(bool forceRefresh = false)
    {
        if (!forceRefresh && _links is not null)
        {
            return _links;
        }

        LastError = null;
        try
        {
            var client = await _clientFactory.GetClientAsync();
            var response = await client.From<InspirationLinkRecord>().Get();
            _links = response.Models
                .OrderBy(l => l.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load inspiration links from Supabase.");
            LastError = "Unable to load data from Supabase. Please check your connection and try again.";
            return _links ?? [];
        }

        return _links;
    }

    public static string ResolveFontFamilyCss(string fontName, IReadOnlyList<FontRecord> fonts)
    {
        var match = fonts.FirstOrDefault(f =>
            string.Equals(f.Name, fontName, StringComparison.OrdinalIgnoreCase));

        if (match is not null && !string.IsNullOrWhiteSpace(match.Family))
        {
            return match.Family;
        }

        return string.IsNullOrWhiteSpace(fontName)
            ? "'Figtree', sans-serif"
            : $"'{fontName.Replace("'", string.Empty)}', sans-serif";
    }

    public static string BuildDesignCssTokens(
        DesignConfig config,
        string? headingFontCss = null,
        string? bodyFontCss = null)
    {
        var display = string.IsNullOrWhiteSpace(headingFontCss)
            ? $"'{config.HeadingFont}', sans-serif"
            : headingFontCss;
        var body = string.IsNullOrWhiteSpace(bodyFontCss)
            ? $"'{config.BodyFont}', sans-serif"
            : bodyFontCss;

        return $@":root {{
  --ui-bg: {config.BgHex};
  --ui-surface: {config.SurfaceHex};
  --ui-primary: {config.PrimaryHex};
  --ui-accent: {config.AccentHex};
  --ui-text: {config.TextHex};
  --ui-muted: {config.MutedHex};
  --ui-radius: {config.RadiusPx}px;
  --ui-font-display: {display};
  --ui-font-body: {body};
}}";
    }

    public static string BuildPaletteCssTokens(ColorPaletteRecord palette) =>
        $@":root {{
  --ui-bg: {palette.BgHex};
  --ui-surface: {palette.SurfaceHex};
  --ui-primary: {palette.PrimaryHex};
  --ui-accent: {palette.AccentHex};
  --ui-text: {palette.TextHex};
  --ui-muted: {palette.MutedHex};
}}";

    public static string BuildFontCssSnippet(FontRecord font) =>
        $@"/* {font.Name} ({font.Category}) */
@import url('{font.GoogleFontsUrl}');

.ui-heading {{
  font-family: {font.Family};
}}";
}
