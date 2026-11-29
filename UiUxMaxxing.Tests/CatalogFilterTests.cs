using UiUxMaxxing.Models;

namespace UiUxMaxxing.Tests;

public sealed class CatalogFilterTests
{
    private static List<DesignRecord> SampleDesigns() =>
    [
        new()
        {
            Id = Guid.NewGuid(),
            Slug = "editorial-saas",
            Title = "Editorial SaaS Landing",
            Description = "Crisp B2B hero",
            TemplateKey = "saas-editorial",
            Platform = "website",
            ScreenType = "landing",
            Theme = "light",
            PrimaryColorTag = "Brass",
            FontsUsed = ["League Spartan", "Figtree"],
            IsWeeklyDrop = true,
            PublishedAt = new DateTimeOffset(2026, 11, 20, 0, 0, 0, TimeSpan.Zero)
        },
        new()
        {
            Id = Guid.NewGuid(),
            Slug = "obsidian-ledger",
            Title = "Obsidian Analytics Ledger",
            Description = "High density dark dashboard",
            TemplateKey = "analytics-ledger",
            Platform = "website",
            ScreenType = "dashboard",
            Theme = "dark",
            PrimaryColorTag = "Cobalt",
            FontsUsed = ["Space Grotesk", "IBM Plex Sans"],
            IsWeeklyDrop = false,
            PublishedAt = new DateTimeOffset(2026, 11, 25, 0, 0, 0, TimeSpan.Zero)
        },
        new()
        {
            Id = Guid.NewGuid(),
            Slug = "mobile-wallet",
            Title = "Kinetic Mobile Wallet",
            Description = "Card stack and quick transfers",
            TemplateKey = "mobile-wallet",
            Platform = "mobile",
            ScreenType = "wallet",
            Theme = "dark",
            PrimaryColorTag = "Emerald",
            FontsUsed = ["Plus Jakarta Sans", "Inter"],
            IsWeeklyDrop = true,
            PublishedAt = new DateTimeOffset(2026, 11, 15, 0, 0, 0, TimeSpan.Zero)
        }
    ];

    [Fact]
    public void DesignFilter_AppliesPlatformThemeColorAndWeeklyDropTogether()
    {
        var designs = SampleDesigns();
        var criteria = new DesignFilterCriteria
        {
            Platform = "mobile",
            Theme = "dark",
            ColorTag = "Emerald",
            WeeklyDropOnly = true
        };

        var result = DesignFilterCriteria.Apply(designs, criteria);

        var item = Assert.Single(result);
        Assert.Equal("mobile-wallet", item.Slug);
        Assert.True(criteria.HasActiveFilters);
    }

    [Fact]
    public void DesignFilter_MatchesFontNamesAndResetsCleanly()
    {
        var designs = SampleDesigns();
        var criteria = new DesignFilterCriteria
        {
            SearchQuery = "IBM Plex Sans",
            SortBy = "title"
        };

        var filtered = DesignFilterCriteria.Apply(designs, criteria);
        Assert.Single(filtered);
        Assert.Equal("obsidian-ledger", filtered[0].Slug);

        criteria.Reset();
        var all = DesignFilterCriteria.Apply(designs, criteria);
        Assert.Equal(3, all.Count);
        Assert.False(criteria.HasActiveFilters);
        Assert.Equal("obsidian-ledger", all[0].Slug); // newest published_at
    }

    [Fact]
    public void DesignFilter_SortsWeeklyDropsFirstWhenRequested()
    {
        var criteria = new DesignFilterCriteria { SortBy = "weekly" };
        var result = DesignFilterCriteria.Apply(SampleDesigns(), criteria);

        Assert.Equal(3, result.Count);
        Assert.True(result[0].IsWeeklyDrop);
        Assert.True(result[1].IsWeeklyDrop);
        Assert.False(result[2].IsWeeklyDrop);
    }

    [Fact]
    public void SecondaryCatalogFilters_MatchCategoryThemeMoodAndTags()
    {
        var fonts = new List<FontRecord>
        {
            new() { Name = "Fraunces", Category = "serif", PairingNotes = "Warm display" },
            new() { Name = "JetBrains Mono", Category = "mono", PairingNotes = "Code tabular" }
        };
        var fontResult = FontFilterCriteria.Apply(fonts, new FontFilterCriteria { Category = "mono", SearchQuery = "tabular" });
        Assert.Single(fontResult);
        Assert.Equal("JetBrains Mono", fontResult[0].Name);

        var animations = new List<AnimationRecord>
        {
            new() { Title = "Spring Lift", Platform = "web", Category = "Cards", Description = "Micro lift" },
            new() { Title = "Sheet Snap", Platform = "app", Category = "Sheets", Description = "Mobile drawer" }
        };
        var animResult = AnimationFilterCriteria.Apply(animations, new AnimationFilterCriteria { Platform = "app", Category = "Sheets" });
        Assert.Single(animResult);
        Assert.Equal("Sheet Snap", animResult[0].Title);

        var palettes = new List<ColorPaletteRecord>
        {
            new() { Name = "Newsprint", Mood = "Editorial", Theme = "light", BgHex = "#E8E8E3", AccentHex = "#BFB21A" },
            new() { Name = "Obsidian", Mood = "Technical", Theme = "dark", BgHex = "#141412", AccentHex = "#D4AF37" }
        };
        var palResult = PaletteFilterCriteria.Apply(palettes, new PaletteFilterCriteria { Theme = "dark", SearchQuery = "#D4AF37" });
        Assert.Single(palResult);
        Assert.Equal("Obsidian", palResult[0].Name);

        var links = new List<InspirationLinkRecord>
        {
            new() { Title = "Mobbin", Category = "Mobile UI", Tags = ["ios", "flows"], Description = "App flows" },
            new() { Title = "Awwwards", Category = "Web Gallery", Tags = ["motion", "typography"], Description = "Websites" }
        };
        var linkResult = ResourceFilterCriteria.Apply(links, new ResourceFilterCriteria { Category = "Mobile UI", SearchQuery = "ios" });
        Assert.Single(linkResult);
        Assert.Equal("Mobbin", linkResult[0].Title);
    }

    [Theory]
    [InlineData("#000000", "#FFFFFF", 21.0, "AAA")]
    [InlineData("#000", "#fff", 21.0, "AAA")]
    [InlineData("#181715", "#E8E8E3", 14.5, "AAA")]
    [InlineData("#FFFFFF", "#FFFFFF", 1.0, "Low")]
    [InlineData("not-a-hex", "#FFFFFF", 1.0, "Low")]
    public void ColorContrastHelper_ComputesExpectedWcagRatioAndBadge(
        string hexA,
        string hexB,
        double expectedMinRatio,
        string expectedBadge)
    {
        var ratio = ColorContrastHelper.CalculateRatio(hexA, hexB);

        Assert.True(ratio >= expectedMinRatio - 0.5, $"Expected ratio >= {expectedMinRatio - 0.5}, got {ratio}");
        Assert.Equal(expectedBadge, ColorContrastHelper.GetWcagBadge(ratio));
        Assert.EndsWith(":1", ColorContrastHelper.FormatRatio(ratio));
    }
}
