using System.Globalization;

namespace UiUxMaxxing.Models;

public sealed class DesignFilterCriteria
{
    public string SearchQuery { get; set; } = string.Empty;
    public string Platform { get; set; } = "all";
    public string ScreenType { get; set; } = "all";
    public string Theme { get; set; } = "all";
    public string ColorTag { get; set; } = "all";
    public bool WeeklyDropOnly { get; set; }
    public string SortBy { get; set; } = "newest";

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(SearchQuery)
        || !string.Equals(Platform, "all", StringComparison.OrdinalIgnoreCase)
        || !string.Equals(ScreenType, "all", StringComparison.OrdinalIgnoreCase)
        || !string.Equals(Theme, "all", StringComparison.OrdinalIgnoreCase)
        || !string.Equals(ColorTag, "all", StringComparison.OrdinalIgnoreCase)
        || WeeklyDropOnly;

    public void Reset()
    {
        SearchQuery = string.Empty;
        Platform = "all";
        ScreenType = "all";
        Theme = "all";
        ColorTag = "all";
        WeeklyDropOnly = false;
        SortBy = "newest";
    }

    public static IReadOnlyList<DesignRecord> Apply(
        IEnumerable<DesignRecord> items,
        DesignFilterCriteria criteria)
    {
        var q = criteria.SearchQuery?.Trim() ?? string.Empty;

        var query = items.Where(d =>
        {
            if (criteria.WeeklyDropOnly && !d.IsWeeklyDrop)
            {
                return false;
            }

            if (!string.Equals(criteria.Platform, "all", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(d.Platform, criteria.Platform, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.Equals(criteria.ScreenType, "all", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(d.ScreenType, criteria.ScreenType, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.Equals(criteria.Theme, "all", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(d.Theme, criteria.Theme, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.Equals(criteria.ColorTag, "all", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(d.PrimaryColorTag, criteria.ColorTag, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(q))
            {
                var matches = d.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || d.Description.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || d.ScreenType.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || d.PrimaryColorTag.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || d.FontsUsed.Any(f => f.Contains(q, StringComparison.OrdinalIgnoreCase));
                if (!matches)
                {
                    return false;
                }
            }

            return true;
        });

        query = criteria.SortBy?.ToLowerInvariant() switch
        {
            "title" => query.OrderBy(d => d.Title, StringComparer.OrdinalIgnoreCase),
            "platform" => query.OrderBy(d => d.Platform, StringComparer.OrdinalIgnoreCase)
                               .ThenBy(d => d.Title, StringComparer.OrdinalIgnoreCase),
            "weekly" => query.OrderByDescending(d => d.IsWeeklyDrop)
                             .ThenByDescending(d => d.PublishedAt),
            _ => query.OrderByDescending(d => d.PublishedAt)
                      .ThenBy(d => d.Title, StringComparer.OrdinalIgnoreCase)
        };

        return query.ToList();
    }
}

public sealed class FontFilterCriteria
{
    public string SearchQuery { get; set; } = string.Empty;
    public string Category { get; set; } = "all";

    public static IReadOnlyList<FontRecord> Apply(
        IEnumerable<FontRecord> items,
        FontFilterCriteria criteria)
    {
        var q = criteria.SearchQuery?.Trim() ?? string.Empty;
        return items
            .Where(f =>
            {
                if (!string.Equals(criteria.Category, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(f.Category, criteria.Category, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.IsNullOrEmpty(q))
                {
                    return f.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || f.Category.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || f.PairingNotes.Contains(q, StringComparison.OrdinalIgnoreCase);
                }

                return true;
            })
            .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

public sealed class AnimationFilterCriteria
{
    public string SearchQuery { get; set; } = string.Empty;
    public string Platform { get; set; } = "all";
    public string Category { get; set; } = "all";

    public static IReadOnlyList<AnimationRecord> Apply(
        IEnumerable<AnimationRecord> items,
        AnimationFilterCriteria criteria)
    {
        var q = criteria.SearchQuery?.Trim() ?? string.Empty;
        return items
            .Where(a =>
            {
                if (!string.Equals(criteria.Platform, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(a.Platform, criteria.Platform, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.Equals(criteria.Category, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(a.Category, criteria.Category, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.IsNullOrEmpty(q))
                {
                    return a.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || a.Description.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || a.Category.Contains(q, StringComparison.OrdinalIgnoreCase);
                }

                return true;
            })
            .OrderBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

public sealed class PaletteFilterCriteria
{
    public string SearchQuery { get; set; } = string.Empty;
    public string Mood { get; set; } = "all";
    public string Theme { get; set; } = "all";

    public static IReadOnlyList<ColorPaletteRecord> Apply(
        IEnumerable<ColorPaletteRecord> items,
        PaletteFilterCriteria criteria)
    {
        var q = criteria.SearchQuery?.Trim() ?? string.Empty;
        return items
            .Where(p =>
            {
                if (!string.Equals(criteria.Theme, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(p.Theme, criteria.Theme, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.Equals(criteria.Mood, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(p.Mood, criteria.Mood, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.IsNullOrEmpty(q))
                {
                    return p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || p.Mood.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || p.BgHex.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || p.AccentHex.Contains(q, StringComparison.OrdinalIgnoreCase);
                }

                return true;
            })
            .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

public sealed class ResourceFilterCriteria
{
    public string SearchQuery { get; set; } = string.Empty;
    public string Category { get; set; } = "all";

    public static IReadOnlyList<InspirationLinkRecord> Apply(
        IEnumerable<InspirationLinkRecord> items,
        ResourceFilterCriteria criteria)
    {
        var q = criteria.SearchQuery?.Trim() ?? string.Empty;
        return items
            .Where(r =>
            {
                if (!string.Equals(criteria.Category, "all", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(r.Category, criteria.Category, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.IsNullOrEmpty(q))
                {
                    return r.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || r.Description.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || r.Category.Contains(q, StringComparison.OrdinalIgnoreCase)
                        || r.Tags.Any(t => t.Contains(q, StringComparison.OrdinalIgnoreCase));
                }

                return true;
            })
            .OrderBy(r => r.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}

public static class ColorContrastHelper
{
    public static double CalculateRatio(string? hexA, string? hexB)
    {
        if (!TryParseHex(hexA, out var r1, out var g1, out var b1)
            || !TryParseHex(hexB, out var r2, out var g2, out var b2))
        {
            return 1.0;
        }

        var l1 = RelativeLuminance(r1, g1, b1);
        var l2 = RelativeLuminance(r2, g2, b2);
        var lighter = Math.Max(l1, l2);
        var darker = Math.Min(l1, l2);
        return (lighter + 0.05) / (darker + 0.05);
    }

    public static string FormatRatio(double ratio) =>
        string.Create(CultureInfo.InvariantCulture, $"{ratio:0.0}:1");

    public static string GetWcagBadge(double ratio) => ratio switch
    {
        >= 7.0 => "AAA",
        >= 4.5 => "AA",
        >= 3.0 => "AA Large",
        _ => "Low"
    };

    private static double RelativeLuminance(byte r, byte g, byte b)
    {
        static double Channel(byte c)
        {
            var s = c / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }

        return (0.2126 * Channel(r)) + (0.7152 * Channel(g)) + (0.0722 * Channel(b));
    }

    private static bool TryParseHex(string? hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        if (string.IsNullOrWhiteSpace(hex))
        {
            return false;
        }

        var span = hex.Trim().AsSpan();
        if (span.StartsWith("#"))
        {
            span = span[1..];
        }

        if (span.Length == 3)
        {
            span = new[] { span[0], span[0], span[1], span[1], span[2], span[2] };
        }

        if (span.Length != 6)
        {
            return false;
        }

        return byte.TryParse(span[0..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r)
            && byte.TryParse(span[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g)
            && byte.TryParse(span[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);
    }
}
