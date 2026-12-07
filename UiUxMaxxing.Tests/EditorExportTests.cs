using UiUxMaxxing.Models;
using UiUxMaxxing.Services;

namespace UiUxMaxxing.Tests;

public sealed class EditorExportTests
{
    [Fact]
    public void BuildStandaloneHtml_EscapesHtmlAndScriptPayloadsAcrossAllUserFields()
    {
        var config = new DesignConfig
        {
            BrandName = "<script>alert('brand')</script>",
            Headline = "\"Headline\" & <img src=x onerror=alert(1)>",
            Subheadline = "Sub <iframe src=\"javascript:evil()\"></iframe>",
            PrimaryCta = "Click <svg onload=alert(1)>",
            SecondaryCta = "Back > Next",
            HeadingFont = "Inter</style><script>xss()</script>",
            BodyFont = "Figtree",
            BgHex = "#E8E8E3",
            SurfaceHex = "#DCDCD6",
            PrimaryHex = "#181715",
            AccentHex = "#BFB21A",
            TextHex = "#181715",
            MutedHex = "#43423D",
            RadiusPx = 6,
            ThemeMode = "light"
        };

        var html = EditorService.BuildStandaloneHtml(
            title: "<script>alert('title')</script>",
            templateKey: "saas-editorial",
            rawConfig: config,
            headingFont: null,
            bodyFont: null);

        Assert.DoesNotContain("<script>alert", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<img src=x", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<iframe", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<svg onload", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>xss", html, StringComparison.OrdinalIgnoreCase);

        Assert.Contains("&lt;script&gt;alert(&#39;title&#39;)&lt;/script&gt;", html);
        Assert.Contains("&lt;script&gt;alert(&#39;brand&#39;)&lt;/script&gt;", html);
        Assert.Contains("--ui-accent: #BFB21A;", html);
    }

    [Fact]
    public void BuildStandaloneHtml_DeduplicatesMatchingGoogleFontLinks()
    {
        var font = new FontRecord
        {
            Name = "Figtree",
            Family = "'Figtree', sans-serif",
            GoogleFontsUrl = "https://fonts.googleapis.com/css2?family=Figtree:wght@400;600&display=swap"
        };

        var html = EditorService.BuildStandaloneHtml(
            "Clean Export",
            "analytics-ledger",
            new DesignConfig { HeadingFont = "Figtree", BodyFont = "Figtree" },
            font,
            font);

        var encodedUrl = System.Net.WebUtility.HtmlEncode(font.GoogleFontsUrl);
        var occurrences = html.Split(encodedUrl, StringSplitOptions.None).Length - 1;
        Assert.Equal(1, occurrences);
        Assert.Contains("Revenue", html);
    }

    [Theory]
    [InlineData(" #bfb21a ", "#181715", "#BFB21A")]
    [InlineData("#abc", "#181715", "#ABC")]
    [InlineData("#181715; background:url(javascript:alert(1))", "#181715", "#181715")]
    [InlineData("rgb(0,0,0)", "#E8E8E3", "#E8E8E3")]
    [InlineData("", "#DCDCD6", "#DCDCD6")]
    public void SanitizeHexColor_RejectsNonHexPayloads(string? input, string fallback, string expected)
    {
        var result = EditorService.SanitizeHexColor(input, fallback);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CloneConfig_ClampsRadiusAndSanitizesColorsWithoutMutatingSource()
    {
        var source = new DesignConfig
        {
            RadiusPx = 999,
            ThemeMode = "DARK",
            BgHex = "invalid",
            AccentHex = "#bfa100"
        };

        var cloned = EditorService.CloneConfig(source);
        cloned.Headline = "Changed";

        Assert.Equal(28, cloned.RadiusPx);
        Assert.Equal("dark", cloned.ThemeMode);
        Assert.Equal("#E8E8E3", cloned.BgHex);
        Assert.Equal("#BFA100", cloned.AccentHex);
        Assert.NotEqual(cloned.Headline, source.Headline);
    }

    [Theory]
    [InlineData("My Brand / Remix #1", "html", "my-brand-remix-1.html")]
    [InlineData("../../../etc/passwd", ".html", "etc-passwd.html")]
    [InlineData("   ", "png", "uiux-maxxing-design.png")]
    public void BuildSafeFileName_SanitizesPathTraversalAndUnsafeCharacters(
        string title,
        string ext,
        string expected)
    {
        var result = EditorService.BuildSafeFileName(title, ext);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CodeExportService_BuildForDesign_GeneratesAllFourEscapedFormats()
    {
        var config = new DesignConfig
        {
            BrandName = "Atelier <script>alert(1)</script>",
            Headline = "Design \"System\" & Tokens",
            Subheadline = "Built for teams",
            PrimaryCta = "Launch",
            SecondaryCta = "Preview",
            HeadingFont = "League Spartan",
            BodyFont = "Figtree",
            BgHex = "#E8E8E3",
            SurfaceHex = "#DCDCD6",
            PrimaryHex = "#181715",
            AccentHex = "#BFB21A",
            TextHex = "#181715",
            MutedHex = "#43423D",
            RadiusPx = 6,
            ThemeMode = "light"
        };

        var bundle = CodeExportService.BuildForDesign(
            "2026 Studio Ledger",
            "analytics-ledger",
            config,
            null,
            null);

        Assert.Contains("<!DOCTYPE html>", bundle.HtmlCss);
        Assert.Contains("export interface Ui2026StudioLedgerProps", bundle.ReactTsx);
        Assert.Contains("export function Ui2026StudioLedger", bundle.ReactTsx);
        Assert.Contains("export interface DesignThemeConfig", bundle.TypeScript);
        Assert.Contains("export function mountDesign", bundle.TypeScript);
        Assert.Contains("#BFB21A", bundle.AiPrompt);
        Assert.Contains("Contrast", bundle.AiPrompt);

        Assert.DoesNotContain("<script>", bundle.HtmlCss, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>", bundle.ReactTsx, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>", bundle.TypeScript, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CodeExportService_BuildForAnimation_GeneratesAllFourFormatsWithReducedMotion()
    {
        var anim = new AnimationRecord
        {
            Title = "Spring Card Lift",
            Description = "Elevates card on hover",
            Platform = "web",
            Category = "Micro-interaction",
            DemoKey = "spring-card",
            TriggerType = "hover",
            CssSnippet = ".card { transition: transform 180ms ease-out; }"
        };

        var bundle = CodeExportService.BuildForAnimation(anim);

        Assert.Contains("prefers-reduced-motion", bundle.HtmlCss);
        Assert.Contains("useReducedMotion", bundle.ReactTsx);
        Assert.Contains("export function attachSpringCardLift", bundle.TypeScript);
        Assert.Contains("Spring Card Lift", bundle.AiPrompt);
    }

    [Fact]
    public void DynamicMotionCatalog_HasEightUniqueSpecimensWithCompleteExportBundles()
    {
        var items = DynamicMotionCatalog.All;
        Assert.Equal(8, items.Count);
        Assert.Equal(8, items.Select(i => i.Slug).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(8, items.Select(i => i.DemoKey).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        foreach (var item in items)
        {
            var bundle = CodeExportService.BuildForDynamicMotion(item);
            Assert.Contains("prefers-reduced-motion", bundle.HtmlCss);
            Assert.Contains("useReducedMotion", bundle.ReactTsx);
            Assert.Contains("prefers-reduced-motion", bundle.TypeScript);
            Assert.Contains(item.Title, bundle.AiPrompt);
        }
    }

    [Fact]
    public void EditorService_CloneConfig_DeepClonesBlocksAndItems()
    {
        var source = new DesignConfig
        {
            BrandName = "Original",
            Blocks = EditorBlockFactory.CreatePreset("saas-launch", new DesignConfig())
        };

        var cloned = EditorService.CloneConfig(source);
        cloned.Blocks[0].Heading = "Mutated Heading";
        cloned.Blocks[2].Items[0].Title = "Mutated Metric";

        Assert.Equal(source.Blocks.Count, cloned.Blocks.Count);
        Assert.NotEqual("Mutated Heading", source.Blocks[0].Heading);
        Assert.NotEqual("Mutated Metric", source.Blocks[2].Items[0].Title);
    }

    [Fact]
    public void ComposedBlocks_ExportAcrossAllFourTabsWithEscaping()
    {
        var config = new DesignConfig
        {
            BrandName = "Studio",
            BgHex = "#E8E8E3",
            SurfaceHex = "#DCDCD6",
            PrimaryHex = "#181715",
            AccentHex = "#BFB21A",
            TextHex = "#181715",
            MutedHex = "#43423D",
            Blocks =
            [
                new EditorBlock
                {
                    Type = "hero",
                    Heading = "Launch <script>alert(1)</script>",
                    Body = "Modular blocks",
                    PrimaryCta = "Start"
                },
                new EditorBlock
                {
                    Type = "stats",
                    Heading = "Metrics",
                    Items = [new EditorBlockItem { Title = "Users", Value = "4,200" }]
                }
            ]
        };

        var bundle = CodeExportService.BuildForDesign("Composed Page", "saas-editorial", config, null, null);

        Assert.Contains("Modular blocks", bundle.HtmlCss);
        Assert.Contains("PageBlockSpec", bundle.ReactTsx);
        Assert.Contains("mountComposedPage", bundle.TypeScript);
        Assert.Contains("2 Composed Sections in Order", bundle.AiPrompt);

        Assert.DoesNotContain("<script>alert", bundle.HtmlCss, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>alert", bundle.ReactTsx, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>alert", bundle.TypeScript, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ComposedBlocks_EditsReflectDynamicallyAcrossAllFourExportTabs()
    {
        var config = new DesignConfig
        {
            Blocks = EditorBlockFactory.CreatePreset("saas-launch", new DesignConfig())
        };

        config.Blocks[1].Heading = "Custom Dynamic Headline";
        config.Blocks[1].Body = "Edited Hero Body Copy";
        config.Blocks[1].PrimaryCta = "Try Live Now";
        config.Blocks[1].SecondaryCta = "Read Spec";
        config.Blocks[2].Items[0].Title = "Custom KPI";
        config.Blocks[2].Items[0].Value = "99.95%";
        config.Blocks[2].Items[0].Subtitle = "Measured live";

        var bundle = CodeExportService.BuildForDesign("Dynamic Test", "saas-editorial", config, null, null);

        foreach (var output in new[] { bundle.HtmlCss, bundle.ReactTsx, bundle.TypeScript, bundle.AiPrompt })
        {
            Assert.Contains("Custom Dynamic Headline", output);
            Assert.Contains("Edited Hero Body Copy", output);
            Assert.Contains("Try Live Now", output);
            Assert.Contains("Read Spec", output);
            Assert.Contains("Custom KPI", output);
            Assert.Contains("99.95%", output);
            Assert.Contains("Measured live", output);
        }
    }

    [Fact]
    public void EditorHistory_SupportsUndoRedoCoalescingAndCapacityLimit()
    {
        var history = new EditorHistory(maxEntries: 3);
        var s0 = new EditorSnapshot(new DesignConfig { Headline = "V0" }, "saas-editorial", false, null, null);
        var s1 = new EditorSnapshot(new DesignConfig { Headline = "V1" }, "saas-editorial", false, null, null);
        var s2 = new EditorSnapshot(new DesignConfig { Headline = "V2" }, "saas-editorial", false, null, null);

        Assert.False(history.CanUndo);
        Assert.False(history.CanRedo);

        history.Push(s0);
        history.Push(s1);
        Assert.True(history.CanUndo);
        Assert.Equal(2, history.UndoCount);

        var undone = history.Undo(s2);
        Assert.NotNull(undone);
        Assert.Equal("V1", undone!.Config.Headline);
        Assert.True(history.CanRedo);

        var redone = history.Redo(undone);
        Assert.NotNull(redone);
        Assert.Equal("V2", redone!.Config.Headline);
        Assert.False(history.CanRedo);

        // Coalescing rapid edits under same key keeps one undo step
        var t0 = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        history.Clear();
        history.PushCoalesced(s0, "blk:1", TimeSpan.FromMilliseconds(800), t0);
        history.PushCoalesced(s1, "blk:1", TimeSpan.FromMilliseconds(800), t0.AddMilliseconds(300));
        Assert.Equal(1, history.UndoCount);

        // Capacity cap
        history.Push(s1);
        history.Push(s2);
        history.Push(s0);
        Assert.Equal(3, history.UndoCount);
    }

    [Fact]
    public void EditorMotionPresets_ExportAcrossAllFourTabsAndPreserveInClone()
    {
        var config = new DesignConfig
        {
            AnimationKey = "fade-rise",
            Blocks =
            [
                new EditorBlock
                {
                    Type = "hero",
                    Heading = "Animated Hero",
                    AnimationKey = "shutter-reveal"
                }
            ]
        };

        var cloned = EditorService.CloneConfig(config);
        Assert.Equal("fade-rise", cloned.AnimationKey);
        Assert.Equal("shutter-reveal", cloned.Blocks[0].AnimationKey);

        var bundle = CodeExportService.BuildForDesign("Motion Page", "saas-editorial", cloned, null, null);
        Assert.Contains("data-anim=\"shutter-reveal\"", bundle.HtmlCss);
        Assert.Contains("prefers-reduced-motion", bundle.HtmlCss);
        Assert.Contains("animationKey: \"shutter-reveal\"", bundle.ReactTsx);
        Assert.Contains("animationKey: \"shutter-reveal\"", bundle.TypeScript);
        Assert.Contains("Shutter Reveal", bundle.AiPrompt);
        Assert.Contains("Fade Rise", bundle.AiPrompt);
    }

    [Fact]
    public void LibraryAnimations_PerComponentAndPerItem_ExportAcrossAllFourTabs()
    {
        var library = new List<AnimationRecord>
        {
            new()
            {
                Title = "Spring Card Lift",
                DemoKey = "spring-card",
                TriggerType = "hover",
                Description = "Spring lift on card hover",
                CssSnippet = ".spring-card-lift { transition: transform 200ms ease-out; }"
            }
        };

        var config = new DesignConfig
        {
            AnimationKey = "fade-rise",
            Blocks =
            [
                new EditorBlock
                {
                    Type = "stats",
                    Heading = "Telemetry",
                    HeadingAnimationKey = "kinetic-word-reveal",
                    CtaAnimationKey = "magnetic-pill",
                    PrimaryCta = "Inspect",
                    Items =
                    [
                        new EditorBlockItem { Title = "Uptime", Value = "99.9%", AnimationKey = "spring-card" },
                        new EditorBlockItem { Title = "Latency", Value = "18ms", AnimationKey = "tilt-card-3d" }
                    ]
                }
            ]
        };

        var cloned = EditorService.CloneConfig(config);
        Assert.Equal("kinetic-word-reveal", cloned.Blocks[0].HeadingAnimationKey);
        Assert.Equal("magnetic-pill", cloned.Blocks[0].CtaAnimationKey);
        Assert.Equal("spring-card", cloned.Blocks[0].Items[0].AnimationKey);
        Assert.Equal("tilt-card-3d", cloned.Blocks[0].Items[1].AnimationKey);

        var bundle = CodeExportService.BuildForDesign("Library Motion Page", "saas-editorial", cloned, null, null, library);

        Assert.Contains("data-anim=\"kinetic-word-reveal\"", bundle.HtmlCss);
        Assert.Contains("data-anim=\"spring-card\"", bundle.HtmlCss);
        Assert.Contains("data-anim=\"tilt-card-3d\"", bundle.HtmlCss);
        Assert.Contains(".spring-card-lift", bundle.HtmlCss);

        Assert.Contains("headingAnimationKey: \"kinetic-word-reveal\"", bundle.ReactTsx);
        Assert.Contains("ctaAnimationKey: \"magnetic-pill\"", bundle.ReactTsx);
        Assert.Contains("animationKey: \"spring-card\"", bundle.ReactTsx);
        Assert.Contains("animationKey: \"tilt-card-3d\"", bundle.ReactTsx);
        Assert.Contains("useReducedMotion", bundle.ReactTsx);

        Assert.Contains("attachLibraryMotion", bundle.TypeScript);
        Assert.Contains("headingAnimationKey: \"kinetic-word-reveal\"", bundle.TypeScript);
        Assert.Contains("animationKey: \"tilt-card-3d\"", bundle.TypeScript);

        Assert.Contains("MANDATORY ANIMATIONS", bundle.AiPrompt);
        Assert.Contains("Spring Card Lift", bundle.AiPrompt);
        Assert.Contains("3D Perspective Tilt Card", bundle.AiPrompt);
        Assert.Contains("Kinetic Word Reveal", bundle.AiPrompt);
        Assert.Contains(".spring-card-lift { transition: transform 200ms ease-out; }", bundle.AiPrompt);
        Assert.Contains("MUST wire up working CSS", bundle.AiPrompt);
        Assert.Contains("Magnetic Action Pill", bundle.AiPrompt);
        Assert.Contains("attachTiltCard", bundle.AiPrompt);
        Assert.Contains("attachMagnetic", bundle.AiPrompt);
        Assert.Contains("runKineticWordReveal", bundle.AiPrompt);
        Assert.Contains("## Reference HTML + CSS Baseline", bundle.AiPrompt);
        Assert.Contains("text-wrap: balance", bundle.AiPrompt);
    }
}
