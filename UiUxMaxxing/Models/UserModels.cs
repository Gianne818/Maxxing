using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace UiUxMaxxing.Models;

[Table("profiles")]
public sealed class ProfileRecord : BaseModel
{
    [PrimaryKey("id", true)]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Column("email")]
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [Column("display_name")]
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    [Column("role")]
    [JsonPropertyName("role")]
    public string Role { get; set; } = "user";

    [Column("created_at")]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonIgnore]
    public bool IsAdmin => string.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase);

    [JsonIgnore]
    public string DisplayLabel
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(DisplayName))
            {
                return DisplayName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(Email))
            {
                var atIdx = Email.IndexOf('@');
                return atIdx > 0 ? Email[..atIdx] : Email;
            }

            return "Designer";
        }
    }

    [JsonIgnore]
    public string Initials
    {
        get
        {
            var label = DisplayLabel.Trim();
            if (string.IsNullOrEmpty(label))
            {
                return "U";
            }

            var parts = label.Split([' ', '.', '_', '-'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return string.Concat(char.ToUpperInvariant(parts[0][0]), char.ToUpperInvariant(parts[1][0]));
            }

            return label.Length >= 2
                ? label[..2].ToUpperInvariant()
                : label[..1].ToUpperInvariant();
        }
    }
}

public sealed record StoredSupabaseSession(string AccessToken, string RefreshToken);

public sealed record AuthResult(
    bool Succeeded,
    bool RequiresEmailConfirmation = false,
    string? ErrorMessage = null);

public enum AuthMode
{
    SignIn,
    SignUp
}
