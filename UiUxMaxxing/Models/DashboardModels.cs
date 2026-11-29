using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace UiUxMaxxing.Models;

public static class CollectionItemTypes
{
    public const string Design = "design";
    public const string Font = "font";
    public const string Animation = "animation";
    public const string Palette = "palette";
    public const string SavedDesign = "saved_design";
    public const string ImportedDesign = "imported_design";

    public static readonly IReadOnlyList<string> All =
    [
        Design,
        Font,
        Animation,
        Palette,
        SavedDesign,
        ImportedDesign
    ];

    public static string Label(string itemType) => itemType switch
    {
        Design => "Design",
        Font => "Font",
        Animation => "Animation",
        Palette => "Palette",
        SavedDesign => "Saved Design",
        ImportedDesign => "Imported Picture",
        _ => "Item"
    };
}

[Table("collections")]
public sealed class CollectionRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [Column("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [Column("description")]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [Column("is_default_favorites")]
    [JsonPropertyName("is_default_favorites")]
    public bool IsDefaultFavorites { get; set; }

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("collection_items")]
public sealed class CollectionItemRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("collection_id")]
    [JsonPropertyName("collection_id")]
    public Guid CollectionId { get; set; }

    [Column("user_id")]
    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [Column("item_type")]
    [JsonPropertyName("item_type")]
    public string ItemType { get; set; } = CollectionItemTypes.Design;

    [Column("item_id")]
    [JsonPropertyName("item_id")]
    public Guid ItemId { get; set; }

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

[Table("imported_designs")]
public sealed class ImportedDesignRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [Column("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Column("notes")]
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [Column("platform")]
    [JsonPropertyName("platform")]
    public string Platform { get; set; } = "website";

    [Column("storage_path")]
    [JsonPropertyName("storage_path")]
    public string StoragePath { get; set; } = string.Empty;

    [Column("public_url")]
    [JsonPropertyName("public_url")]
    public string PublicUrl { get; set; } = string.Empty;

    [Column("extracted_colors")]
    [JsonPropertyName("extracted_colors")]
    public List<string> ExtractedColors { get; set; } = [];

    [Column("tags")]
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed record CollectionPickerRequest(string ItemType, Guid ItemId, string ItemTitle);

public sealed record ImportValidationResult(bool IsValid, string? ErrorMessage, string NormalizedExtension);
