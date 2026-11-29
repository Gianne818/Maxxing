using UiUxMaxxing.Models;
using PostgrestOperator = Supabase.Postgrest.Constants.Operator;
using StorageFileOptions = Supabase.Storage.FileOptions;

namespace UiUxMaxxing.Services;

/// <summary>
/// Validates and manages user-imported reference pictures in Supabase Storage (`imported-designs` bucket)
/// and metadata rows in `public.imported_designs`.
/// </summary>
public sealed class ImportService
{
    public const string BucketName = "imported-designs";
    public const long MaxUploadBytes = 10L * 1024L * 1024L; // 10 MB

    private static readonly Dictionary<string, string> AllowedMimeToExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/png"] = ".png",
        ["image/jpeg"] = ".jpg",
        ["image/jpg"] = ".jpg",
        ["image/webp"] = ".webp"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp"
    };

    private readonly SupabaseClientFactory _clientFactory;
    private readonly SupabaseSessionService _session;
    private readonly CollectionService _collections;
    private readonly ILogger<ImportService> _logger;

    public ImportService(
        SupabaseClientFactory clientFactory,
        SupabaseSessionService session,
        CollectionService collections,
        ILogger<ImportService> logger)
    {
        _clientFactory = clientFactory;
        _session = session;
        _collections = collections;
        _logger = logger;
    }

    public static ImportValidationResult ValidateUpload(string? fileName, string? contentType, long sizeBytes)
    {
        if (sizeBytes <= 0)
        {
            return new ImportValidationResult(false, "Selected file is empty.", string.Empty);
        }

        if (sizeBytes > MaxUploadBytes)
        {
            return new ImportValidationResult(false, "Image exceeds the 10 MB upload limit.", string.Empty);
        }

        var ext = Path.GetExtension(fileName ?? string.Empty).Trim().ToLowerInvariant();
        if (ext == ".jpeg")
        {
            ext = ".jpg";
        }

        var hasValidMime = !string.IsNullOrWhiteSpace(contentType) && AllowedMimeToExt.TryGetValue(contentType.Trim(), out _);
        var hasValidExt = !string.IsNullOrWhiteSpace(ext) && AllowedExtensions.Contains(ext);

        if (!hasValidMime && !hasValidExt)
        {
            return new ImportValidationResult(false, "Only PNG, JPG, and WebP images are supported.", string.Empty);
        }

        if (!string.IsNullOrWhiteSpace(contentType) && !hasValidMime)
        {
            return new ImportValidationResult(false, "Only PNG, JPG, and WebP images are supported.", string.Empty);
        }

        var normalizedExt = hasValidExt
            ? ext
            : AllowedMimeToExt[contentType!.Trim()];

        return new ImportValidationResult(true, null, normalizedExt);
    }

    public static string NormalizePlatform(string? platform) => platform?.Trim().ToLowerInvariant() switch
    {
        "mobile" => "mobile",
        "other" => "other",
        _ => "website"
    };

    public async Task<IReadOnlyList<ImportedDesignRecord>> GetUserImportedDesignsAsync()
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return [];
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            var res = await client
                .From<ImportedDesignRecord>()
                .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
                .Get();

            return res.Models
                .OrderByDescending(i => i.CreatedAt)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load imported designs for user {UserId}", _session.UserId);
            return [];
        }
    }

    public async Task<ImportedDesignRecord> UploadImportedDesignAsync(
        byte[] bytes,
        string fileName,
        string contentType,
        string title,
        string? notes,
        string platform,
        IReadOnlyList<string> extractedColors,
        IReadOnlyList<string> tags,
        Guid? targetCollectionId = null)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to import reference pictures.");
        }

        var validation = ValidateUpload(fileName, contentType, bytes.LongLength);
        if (!validation.IsValid)
        {
            throw new InvalidOperationException(validation.ErrorMessage ?? "Invalid image file.");
        }

        var cleanTitle = string.IsNullOrWhiteSpace(title)
            ? Path.GetFileNameWithoutExtension(fileName)
            : title.Trim();
        if (string.IsNullOrWhiteSpace(cleanTitle))
        {
            cleanTitle = "Imported Reference";
        }
        if (cleanTitle.Length > 120)
        {
            cleanTitle = cleanTitle[..120];
        }

        var cleanNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        var cleanColors = extractedColors
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => EditorService.SanitizeHexColor(c, "#181715"))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(5)
            .ToList();

        var cleanTags = tags
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim().ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(8)
            .ToList();

        var safeContentType = string.IsNullOrWhiteSpace(contentType)
            ? (validation.NormalizedExtension == ".png" ? "image/png" : validation.NormalizedExtension == ".webp" ? "image/webp" : "image/jpeg")
            : contentType.Trim();

        var storagePath = $"{_session.UserId.Value}/{Guid.NewGuid():N}{validation.NormalizedExtension}";
        var client = await _clientFactory.GetClientAsync();
        var bucket = client.Storage.From(BucketName);

        await bucket.Upload(bytes, storagePath, new StorageFileOptions
        {
            ContentType = safeContentType,
            Upsert = false
        });

        var publicUrl = bucket.GetPublicUrl(storagePath);

        var record = new ImportedDesignRecord
        {
            UserId = _session.UserId.Value,
            Title = cleanTitle,
            Notes = cleanNotes,
            Platform = NormalizePlatform(platform),
            StoragePath = storagePath,
            PublicUrl = publicUrl,
            ExtractedColors = cleanColors,
            Tags = cleanTags,
            CreatedAt = DateTimeOffset.UtcNow
        };

        try
        {
            var inserted = await client.From<ImportedDesignRecord>().Insert(record);
            var saved = inserted.Models.FirstOrDefault() ?? record;

            if (targetCollectionId.HasValue && saved.Id != Guid.Empty)
            {
                await _collections.AddItemToCollectionIfMissingAsync(
                    targetCollectionId.Value,
                    CollectionItemTypes.ImportedDesign,
                    saved.Id);
            }

            return saved;
        }
        catch
        {
            try
            {
                await bucket.Remove(new List<string> { storagePath });
            }
            catch (Exception cleanupEx)
            {
                _logger.LogDebug(cleanupEx, "Failed to roll back uploaded Storage object {Path}", storagePath);
            }
            throw;
        }
    }

    public async Task DeleteImportedDesignAsync(ImportedDesignRecord item)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to delete imported designs.");
        }

        var client = await _clientFactory.GetClientAsync();

        if (!string.IsNullOrWhiteSpace(item.StoragePath))
        {
            try
            {
                await client.Storage.From(BucketName).Remove(new List<string> { item.StoragePath });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Storage removal warning for {Path}; continuing DB cleanup.", item.StoragePath);
            }
        }

        await _collections.RemoveItemFromAllCollectionsAsync(CollectionItemTypes.ImportedDesign, item.Id);

        await client
            .From<ImportedDesignRecord>()
            .Filter("id", PostgrestOperator.Equals, item.Id.ToString())
            .Delete();
    }
}
