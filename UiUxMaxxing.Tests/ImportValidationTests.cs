using UiUxMaxxing.Services;

namespace UiUxMaxxing.Tests;

public sealed class ImportValidationTests
{
    [Theory]
    [InlineData("screen.png", "image/png", 1024, true, ".png")]
    [InlineData("shot.JPEG", "image/jpeg", 2048, true, ".jpg")]
    [InlineData("mockup.webp", "image/webp", 4096, true, ".webp")]
    [InlineData("exact-limit.png", "image/png", ImportService.MaxUploadBytes, true, ".png")]
    public void ValidateUpload_AcceptsSupportedImagesWithin10MbLimit(
        string fileName,
        string contentType,
        long sizeBytes,
        bool expectedValid,
        string expectedExt)
    {
        var result = ImportService.ValidateUpload(fileName, contentType, sizeBytes);

        Assert.Equal(expectedValid, result.IsValid);
        Assert.Null(result.ErrorMessage);
        Assert.Equal(expectedExt, result.NormalizedExtension);
    }

    [Theory]
    [InlineData("empty.png", "image/png", 0)]
    [InlineData("oversized.png", "image/png", ImportService.MaxUploadBytes + 1)]
    [InlineData("vector.svg", "image/svg+xml", 512)]
    [InlineData("payload.html", "text/html", 512)]
    [InlineData("disguised.png", "application/x-msdownload", 512)]
    public void ValidateUpload_RejectsEmptyOversizedOrUnsupportedFiles(
        string fileName,
        string contentType,
        long sizeBytes)
    {
        var result = ImportService.ValidateUpload(fileName, contentType, sizeBytes);

        Assert.False(result.IsValid);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
    }

    [Theory]
    [InlineData("Mobile", "mobile")]
    [InlineData("other", "other")]
    [InlineData("WEBSITE", "website")]
    [InlineData("unknown", "website")]
    public void NormalizePlatform_DefaultsUnsupportedValuesToWebsite(string raw, string expected)
    {
        Assert.Equal(expected, ImportService.NormalizePlatform(raw));
    }

    [Fact]
    public void AdminSlugifyAndIsoWeek_FormatPredictably()
    {
        Assert.Equal("neo-brutalist-pass-26", AdminStudioService.Slugify("  Neo-Brutalist Pass #26!! "));
        Assert.Matches("^\\d{4}-W\\d{2}$", AdminStudioService.CurrentIsoWeekString());
    }
}
