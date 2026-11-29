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
}
