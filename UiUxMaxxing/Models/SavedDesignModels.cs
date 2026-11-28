using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace UiUxMaxxing.Models;

[Table("saved_designs")]
public sealed class SavedDesignRecord : BaseModel
{
    [PrimaryKey("id", false)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [Column("base_design_id")]
    [JsonPropertyName("base_design_id")]
    public Guid? BaseDesignId { get; set; }

    [Column("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Column("template_key")]
    [JsonPropertyName("template_key")]
    public string TemplateKey { get; set; } = "saas-editorial";

    [Column("editor_config")]
    [JsonPropertyName("editor_config")]
    public DesignConfig EditorConfig { get; set; } = new();

    [Column("updated_at")]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; }

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}
