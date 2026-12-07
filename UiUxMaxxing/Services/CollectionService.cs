using UiUxMaxxing.Models;
using PostgrestOperator = Supabase.Postgrest.Constants.Operator;

namespace UiUxMaxxing.Services;

/// <summary>
/// Scoped service managing per-user Favorites, custom collections, and item memberships in Supabase.
/// </summary>
public sealed class CollectionService : IDisposable
{
    private readonly SupabaseClientFactory _clientFactory;
    private readonly SupabaseSessionService _session;
    private readonly ILogger<CollectionService> _logger;

    private List<CollectionRecord>? _collectionsCache;
    private List<CollectionItemRecord>? _itemsCache;
    private Guid? _cachedUserId;

    public CollectionService(
        SupabaseClientFactory clientFactory,
        SupabaseSessionService session,
        ILogger<CollectionService> logger)
    {
        _clientFactory = clientFactory;
        _session = session;
        _logger = logger;
        _session.SessionChanged += HandleSessionChanged;
    }

    public event Action? CollectionsChanged;

    private void HandleSessionChanged()
    {
        if (_cachedUserId != _session.UserId)
        {
            InvalidateCache();
            CollectionsChanged?.Invoke();
        }
    }

    public void InvalidateCache()
    {
        _collectionsCache = null;
        _itemsCache = null;
        _cachedUserId = _session.UserId;
    }

    public async Task<IReadOnlyList<CollectionRecord>> GetUserCollectionsAsync(bool forceRefresh = false)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return [];
        }

        if (!forceRefresh && _collectionsCache is not null && _cachedUserId == _session.UserId)
        {
            return _collectionsCache;
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            var res = await client
                .From<CollectionRecord>()
                .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
                .Get();

            var ordered = res.Models
                .OrderByDescending(c => c.IsDefaultFavorites)
                .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (!ordered.Any(c => c.IsDefaultFavorites))
            {
                var created = await EnsureDefaultFavoritesAsync();
                if (created is not null)
                {
                    ordered.Insert(0, created);
                }
            }

            _collectionsCache = ordered;
            _cachedUserId = _session.UserId;
            return ordered;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load collections for user {UserId}", _session.UserId);
            return [];
        }
    }

    public async Task<IReadOnlyList<CollectionItemRecord>> GetUserCollectionItemsAsync(bool forceRefresh = false)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return [];
        }

        if (!forceRefresh && _itemsCache is not null && _cachedUserId == _session.UserId)
        {
            return _itemsCache;
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            var res = await client
                .From<CollectionItemRecord>()
                .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
                .Get();

            _itemsCache = res.Models
                .OrderByDescending(i => i.CreatedAt)
                .ToList();
            _cachedUserId = _session.UserId;
            return _itemsCache;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load collection items for user {UserId}", _session.UserId);
            return [];
        }
    }

    public async Task<CollectionRecord?> EnsureDefaultFavoritesAsync()
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return null;
        }

        try
        {
            var client = await _clientFactory.GetClientAsync();
            var existing = await client
                .From<CollectionRecord>()
                .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
                .Filter("is_default_favorites", PostgrestOperator.Equals, "true")
                .Get();

            var fav = existing.Models.FirstOrDefault();
            if (fav is not null)
            {
                return fav;
            }

            var created = new CollectionRecord
            {
                UserId = _session.UserId.Value,
                Name = "Favorites",
                Description = "Your default saved items.",
                IsDefaultFavorites = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var inserted = await client.From<CollectionRecord>().Insert(created);
            return inserted.Models.FirstOrDefault() ?? created;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to ensure default Favorites collection.");
            return null;
        }
    }

    public async Task<HashSet<Guid>> GetCollectionIdsForItemAsync(string itemType, Guid itemId)
    {
        var items = await GetUserCollectionItemsAsync();
        return items
            .Where(i => string.Equals(i.ItemType, itemType, StringComparison.OrdinalIgnoreCase) && i.ItemId == itemId)
            .Select(i => i.CollectionId)
            .ToHashSet();
    }

    public async Task<bool> IsItemSavedAnywhereAsync(string itemType, Guid itemId)
    {
        var items = await GetUserCollectionItemsAsync();
        return items.Any(i => string.Equals(i.ItemType, itemType, StringComparison.OrdinalIgnoreCase) && i.ItemId == itemId);
    }

    public async Task<CollectionRecord> CreateCollectionAsync(string name, string? description = null)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to create a collection.");
        }

        var cleanName = (name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            throw new ArgumentException("Collection name cannot be empty.", nameof(name));
        }
        if (cleanName.Length > 60)
        {
            cleanName = cleanName[..60];
        }

        var cleanDesc = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (cleanDesc is not null && cleanDesc.Length > 200)
        {
            cleanDesc = cleanDesc[..200];
        }

        var client = await _clientFactory.GetClientAsync();
        var record = new CollectionRecord
        {
            UserId = _session.UserId.Value,
            Name = cleanName,
            Description = cleanDesc,
            IsDefaultFavorites = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var res = await client.From<CollectionRecord>().Insert(record);
        var saved = res.Models.FirstOrDefault() ?? record;

        InvalidateCache();
        CollectionsChanged?.Invoke();
        return saved;
    }

    public async Task<CollectionRecord> RenameCollectionAsync(Guid collectionId, string newName, string? newDescription = null)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to rename a collection.");
        }

        var collections = await GetUserCollectionsAsync();
        var target = collections.FirstOrDefault(c => c.Id == collectionId)
            ?? throw new InvalidOperationException("Collection not found.");

        if (target.IsDefaultFavorites)
        {
            throw new InvalidOperationException("The default Favorites collection cannot be renamed.");
        }

        var cleanName = (newName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanName))
        {
            throw new ArgumentException("Collection name cannot be empty.", nameof(newName));
        }
        if (cleanName.Length > 60)
        {
            cleanName = cleanName[..60];
        }

        var updated = new CollectionRecord
        {
            Id = target.Id,
            UserId = target.UserId,
            Name = cleanName,
            Description = newDescription is null ? target.Description : (string.IsNullOrWhiteSpace(newDescription) ? null : newDescription.Trim()),
            IsDefaultFavorites = false,
            CreatedAt = target.CreatedAt
        };

        var client = await _clientFactory.GetClientAsync();
        var res = await client.From<CollectionRecord>().Update(updated);

        InvalidateCache();
        CollectionsChanged?.Invoke();
        return res.Models.FirstOrDefault() ?? updated;
    }

    public async Task DeleteCollectionAsync(Guid collectionId)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to delete a collection.");
        }

        var collections = await GetUserCollectionsAsync();
        var target = collections.FirstOrDefault(c => c.Id == collectionId);
        if (target is null)
        {
            return;
        }
        if (target.IsDefaultFavorites)
        {
            throw new InvalidOperationException("The default Favorites collection cannot be deleted.");
        }

        var client = await _clientFactory.GetClientAsync();
        await client
            .From<CollectionRecord>()
            .Filter("id", PostgrestOperator.Equals, collectionId.ToString())
            .Delete();

        InvalidateCache();
        CollectionsChanged?.Invoke();
    }

    /// <summary>
    /// Adds or removes an item in a specific collection. Returns true if the item is now in the collection.
    /// </summary>
    public async Task<bool> ToggleItemInCollectionAsync(Guid collectionId, string itemType, Guid itemId)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            throw new InvalidOperationException("Sign in to update collections.");
        }

        var items = await GetUserCollectionItemsAsync();
        var existing = items.FirstOrDefault(i =>
            i.CollectionId == collectionId &&
            string.Equals(i.ItemType, itemType, StringComparison.OrdinalIgnoreCase) &&
            i.ItemId == itemId);

        var client = await _clientFactory.GetClientAsync();

        if (existing is not null)
        {
            await client
                .From<CollectionItemRecord>()
                .Filter("id", PostgrestOperator.Equals, existing.Id.ToString())
                .Delete();

            InvalidateCache();
            CollectionsChanged?.Invoke();
            return false;
        }

        var record = new CollectionItemRecord
        {
            CollectionId = collectionId,
            UserId = _session.UserId.Value,
            ItemType = itemType,
            ItemId = itemId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await client.From<CollectionItemRecord>().Insert(record);

        InvalidateCache();
        CollectionsChanged?.Invoke();
        return true;
    }

    public async Task AddItemToCollectionIfMissingAsync(Guid collectionId, string itemType, Guid itemId)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return;
        }

        var items = await GetUserCollectionItemsAsync();
        var exists = items.Any(i =>
            i.CollectionId == collectionId &&
            string.Equals(i.ItemType, itemType, StringComparison.OrdinalIgnoreCase) &&
            i.ItemId == itemId);

        if (exists)
        {
            return;
        }

        var client = await _clientFactory.GetClientAsync();
        var record = new CollectionItemRecord
        {
            CollectionId = collectionId,
            UserId = _session.UserId.Value,
            ItemType = itemType,
            ItemId = itemId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await client.From<CollectionItemRecord>().Insert(record);
        InvalidateCache();
        CollectionsChanged?.Invoke();
    }

    public async Task RemoveItemFromAllCollectionsAsync(string itemType, Guid itemId)
    {
        if (!_session.IsAuthenticated || _session.UserId is null)
        {
            return;
        }

        var client = await _clientFactory.GetClientAsync();
        await client
            .From<CollectionItemRecord>()
            .Filter("user_id", PostgrestOperator.Equals, _session.UserId.Value.ToString())
            .Filter("item_type", PostgrestOperator.Equals, itemType)
            .Filter("item_id", PostgrestOperator.Equals, itemId.ToString())
            .Delete();

        InvalidateCache();
        CollectionsChanged?.Invoke();
    }

    public void Dispose()
    {
        _session.SessionChanged -= HandleSessionChanged;
    }
}
