using System.Globalization;
using System.Text.RegularExpressions;
using UiUxMaxxing.Models;
using PostgrestOperator = Supabase.Postgrest.Constants.Operator;

namespace UiUxMaxxing.Services;

/// <summary>
/// Admin-only CRUD manager for public catalog tables and Weekly Drop publishing.
/// Both the service guard and Supabase RLS (public.is_admin(auth.uid())) enforce role='admin'.
/// </summary>
public sealed partial class AdminStudioService
{
    private readonly SupabaseClientFactory _clientFactory;
    private readonly SupabaseSessionService _session;
    private readonly CatalogService _catalog;
    private readonly ILogger<AdminStudioService> _logger;

    public AdminStudioService(
        SupabaseClientFactory clientFactory,
        SupabaseSessionService session,
        CatalogService catalog,
        ILogger<AdminStudioService> logger)
    {
        _clientFactory = clientFactory;
        _session = session;
        _catalog = catalog;
        _logger = logger;
    }

    public static string CurrentIsoWeekString()
    {
        var now = DateTime.UtcNow;
        var week = ISOWeek.GetWeekOfYear(now);
        var year = ISOWeek.GetYear(now);
        return $"{year}-W{week:D2}";
    }

    public static string Slugify(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return $"item-{Guid.NewGuid():N}"[..12];
        }

        var lower = input.Trim().ToLowerInvariant();
        var clean = SlugRegex().Replace(lower, "-").Trim('-');
        return string.IsNullOrWhiteSpace(clean) ? $"item-{Guid.NewGuid():N}"[..12] : clean;
    }

    private void EnsureAdmin()
    {
        if (!_session.IsAuthenticated || !_session.IsAdmin)
        {
            throw new UnauthorizedAccessException("Admin privileges are required to modify the public catalog.");
        }
    }

    public async Task<DesignRecord> SaveDesignAsync(DesignRecord input, bool isNew)
    {
        EnsureAdmin();

        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new ArgumentException("Design title is required.");
        }

        var now = DateTimeOffset.UtcNow;
        var cleanCfg = EditorService.CloneConfig(input.DefaultConfig);
        if (string.IsNullOrWhiteSpace(cleanCfg.BrandName)) cleanCfg.BrandName = input.Title.Trim();
        if (string.IsNullOrWhiteSpace(cleanCfg.Headline)) cleanCfg.Headline = input.Title.Trim();
        if (string.IsNullOrWhiteSpace(cleanCfg.Subheadline)) cleanCfg.Subheadline = input.Description.Trim();
        if (string.IsNullOrWhiteSpace(cleanCfg.PrimaryCta)) cleanCfg.PrimaryCta = "Get started";
        if (string.IsNullOrWhiteSpace(cleanCfg.SecondaryCta)) cleanCfg.SecondaryCta = "Explore";

        var fontsUsed = new List<string> { cleanCfg.HeadingFont, cleanCfg.BodyFont }
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var record = new DesignRecord
        {
            Id = isNew ? Guid.Empty : input.Id,
            Slug = string.IsNullOrWhiteSpace(input.Slug) ? Slugify(input.Title) : Slugify(input.Slug),
            Title = input.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(input.Description) ? "Curated UI specimen." : input.Description.Trim(),
            TemplateKey = string.IsNullOrWhiteSpace(input.TemplateKey) ? "saas-editorial" : input.TemplateKey.Trim(),
            Platform = input.Platform == "mobile" ? "mobile" : "website",
            ScreenType = string.IsNullOrWhiteSpace(input.ScreenType) ? "landing" : input.ScreenType.Trim().ToLowerInvariant(),
            Theme = input.Theme == "dark" ? "dark" : "light",
            PrimaryColorTag = string.IsNullOrWhiteSpace(input.PrimaryColorTag) ? "Brass" : input.PrimaryColorTag.Trim(),
            FontsUsed = fontsUsed,
            DefaultConfig = cleanCfg,
            IsWeeklyDrop = input.IsWeeklyDrop,
            DropWeek = input.IsWeeklyDrop
                ? (string.IsNullOrWhiteSpace(input.DropWeek) ? CurrentIsoWeekString() : input.DropWeek.Trim())
                : (string.IsNullOrWhiteSpace(input.DropWeek) ? null : input.DropWeek.Trim()),
            PublishedAt = isNew ? now : (input.PublishedAt == default ? now : input.PublishedAt),
            CreatedAt = isNew ? now : (input.CreatedAt == default ? now : input.CreatedAt)
        };

        var client = await _clientFactory.GetClientAsync();
        var res = isNew
            ? await client.From<DesignRecord>().Insert(record)
            : await client.From<DesignRecord>().Update(record);

        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? record;
    }

    public async Task<DesignRecord> PublishWeeklyDropAsync(DesignRecord design, bool publish, string? dropWeek = null)
    {
        EnsureAdmin();

        design.IsWeeklyDrop = publish;
        if (publish)
        {
            design.DropWeek = string.IsNullOrWhiteSpace(dropWeek)
                ? (string.IsNullOrWhiteSpace(design.DropWeek) ? CurrentIsoWeekString() : design.DropWeek)
                : dropWeek.Trim();
            design.PublishedAt = DateTimeOffset.UtcNow;
        }

        var client = await _clientFactory.GetClientAsync();
        var res = await client.From<DesignRecord>().Update(design);
        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? design;
    }

    public async Task DeleteDesignAsync(Guid id)
    {
        EnsureAdmin();
        var client = await _clientFactory.GetClientAsync();
        await client.From<DesignRecord>().Filter("id", PostgrestOperator.Equals, id.ToString()).Delete();
        _catalog.InvalidateCache();
    }

    public async Task<FontRecord> SaveFontAsync(FontRecord input, bool isNew)
    {
        EnsureAdmin();

        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new ArgumentException("Font name is required.");
        }

        var cleanName = input.Name.Trim();
        var cat = input.Category?.Trim().ToLowerInvariant() switch
        {
            "display" => "display",
            "serif" => "serif",
            "mono" => "mono",
            _ => "sans"
        };

        var weights = input.Weights.Where(w => w >= 100 && w <= 900).Distinct().OrderBy(w => w).ToList();
        if (weights.Count == 0)
        {
            weights = [400, 600, 700];
        }

        var defaultFallback = cat switch
        {
            "serif" => "serif",
            "mono" => "monospace",
            _ => "sans-serif"
        };

        var record = new FontRecord
        {
            Id = isNew ? Guid.Empty : input.Id,
            Name = cleanName,
            Family = string.IsNullOrWhiteSpace(input.Family) ? $"'{cleanName}', {defaultFallback}" : input.Family.Trim(),
            Category = cat,
            Weights = weights,
            GoogleFontsUrl = string.IsNullOrWhiteSpace(input.GoogleFontsUrl)
                ? $"https://fonts.googleapis.com/css2?family={Uri.EscapeDataString(cleanName).Replace("%20", "+")}:wght@{string.Join(";", weights)}&display=swap"
                : input.GoogleFontsUrl.Trim(),
            SampleText = string.IsNullOrWhiteSpace(input.SampleText)
                ? "Pack my box with five dozen liquor jugs."
                : input.SampleText.Trim(),
            PairingNotes = string.IsNullOrWhiteSpace(input.PairingNotes)
                ? "Clean geometric clarity for display and UI hierarchy."
                : input.PairingNotes.Trim(),
            CreatedAt = isNew ? DateTimeOffset.UtcNow : (input.CreatedAt == default ? DateTimeOffset.UtcNow : input.CreatedAt)
        };

        var client = await _clientFactory.GetClientAsync();
        var res = isNew
            ? await client.From<FontRecord>().Insert(record)
            : await client.From<FontRecord>().Update(record);

        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? record;
    }

    public async Task DeleteFontAsync(Guid id)
    {
        EnsureAdmin();
        var client = await _clientFactory.GetClientAsync();
        await client.From<FontRecord>().Filter("id", PostgrestOperator.Equals, id.ToString()).Delete();
        _catalog.InvalidateCache();
    }

    public async Task<AnimationRecord> SaveAnimationAsync(AnimationRecord input, bool isNew)
    {
        EnsureAdmin();

        if (string.IsNullOrWhiteSpace(input.Title))
        {
            throw new ArgumentException("Animation title is required.");
        }

        var trigger = input.TriggerType?.Trim().ToLowerInvariant() switch
        {
            "click" => "click",
            "loop" => "loop",
            _ => "hover"
        };

        var record = new AnimationRecord
        {
            Id = isNew ? Guid.Empty : input.Id,
            Slug = string.IsNullOrWhiteSpace(input.Slug) ? Slugify(input.Title) : Slugify(input.Slug),
            Title = input.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(input.Description) ? "Calibrated micro-interaction." : input.Description.Trim(),
            Platform = input.Platform == "app" ? "app" : "web",
            Category = string.IsNullOrWhiteSpace(input.Category) ? "Micro-interaction" : input.Category.Trim(),
            DemoKey = string.IsNullOrWhiteSpace(input.DemoKey) ? "spring-card" : input.DemoKey.Trim(),
            CssSnippet = string.IsNullOrWhiteSpace(input.CssSnippet)
                ? "transition: transform 280ms cubic-bezier(0.22, 1, 0.36, 1);"
                : input.CssSnippet.Trim(),
            TriggerType = trigger,
            CreatedAt = isNew ? DateTimeOffset.UtcNow : (input.CreatedAt == default ? DateTimeOffset.UtcNow : input.CreatedAt)
        };

        var client = await _clientFactory.GetClientAsync();
        var res = isNew
            ? await client.From<AnimationRecord>().Insert(record)
            : await client.From<AnimationRecord>().Update(record);

        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? record;
    }

    public async Task DeleteAnimationAsync(Guid id)
    {
        EnsureAdmin();
        var client = await _clientFactory.GetClientAsync();
        await client.From<AnimationRecord>().Filter("id", PostgrestOperator.Equals, id.ToString()).Delete();
        _catalog.InvalidateCache();
    }

    public async Task<ColorPaletteRecord> SavePaletteAsync(ColorPaletteRecord input, bool isNew)
    {
        EnsureAdmin();

        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new ArgumentException("Palette name is required.");
        }

        var record = new ColorPaletteRecord
        {
            Id = isNew ? Guid.Empty : input.Id,
            Name = input.Name.Trim(),
            Mood = string.IsNullOrWhiteSpace(input.Mood) ? "Editorial" : input.Mood.Trim(),
            Theme = input.Theme == "dark" ? "dark" : "light",
            BgHex = EditorService.SanitizeHexColor(input.BgHex, "#E8E8E3"),
            SurfaceHex = EditorService.SanitizeHexColor(input.SurfaceHex, "#DCDCD6"),
            PrimaryHex = EditorService.SanitizeHexColor(input.PrimaryHex, "#181715"),
            AccentHex = EditorService.SanitizeHexColor(input.AccentHex, "#BFB21A"),
            TextHex = EditorService.SanitizeHexColor(input.TextHex, "#181715"),
            MutedHex = EditorService.SanitizeHexColor(input.MutedHex, "#43423D"),
            CreatedAt = isNew ? DateTimeOffset.UtcNow : (input.CreatedAt == default ? DateTimeOffset.UtcNow : input.CreatedAt)
        };

        var client = await _clientFactory.GetClientAsync();
        var res = isNew
            ? await client.From<ColorPaletteRecord>().Insert(record)
            : await client.From<ColorPaletteRecord>().Update(record);

        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? record;
    }

    public async Task DeletePaletteAsync(Guid id)
    {
        EnsureAdmin();
        var client = await _clientFactory.GetClientAsync();
        await client.From<ColorPaletteRecord>().Filter("id", PostgrestOperator.Equals, id.ToString()).Delete();
        _catalog.InvalidateCache();
    }

    public async Task<InspirationLinkRecord> SaveLinkAsync(InspirationLinkRecord input, bool isNew)
    {
        EnsureAdmin();

        if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Url))
        {
            throw new ArgumentException("Site title and URL are required.");
        }

        var url = input.Url.Trim();
        if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            && !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        {
            url = "https://" + url;
        }

        var tags = input.Tags
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var record = new InspirationLinkRecord
        {
            Id = isNew ? Guid.Empty : input.Id,
            Title = input.Title.Trim(),
            Url = url,
            Description = string.IsNullOrWhiteSpace(input.Description) ? "Curated design reference." : input.Description.Trim(),
            Category = string.IsNullOrWhiteSpace(input.Category) ? "Design Archive" : input.Category.Trim(),
            Tags = tags,
            CreatedAt = isNew ? DateTimeOffset.UtcNow : (input.CreatedAt == default ? DateTimeOffset.UtcNow : input.CreatedAt)
        };

        var client = await _clientFactory.GetClientAsync();
        var res = isNew
            ? await client.From<InspirationLinkRecord>().Insert(record)
            : await client.From<InspirationLinkRecord>().Update(record);

        _catalog.InvalidateCache();
        return res.Models.FirstOrDefault() ?? record;
    }

    public async Task DeleteLinkAsync(Guid id)
    {
        EnsureAdmin();
        var client = await _clientFactory.GetClientAsync();
        await client.From<InspirationLinkRecord>().Filter("id", PostgrestOperator.Equals, id.ToString()).Delete();
        _catalog.InvalidateCache();
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex SlugRegex();
}
