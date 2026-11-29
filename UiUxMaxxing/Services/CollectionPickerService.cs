using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

/// <summary>
/// Coordinates opening the native CollectionPickerDialog from any catalog page or Editor,
/// automatically gating unauthenticated users via AuthModalService.
/// </summary>
public sealed class CollectionPickerService
{
    private readonly SupabaseSessionService _session;
    private readonly AuthModalService _authModal;

    public CollectionPickerService(SupabaseSessionService session, AuthModalService authModal)
    {
        _session = session;
        _authModal = authModal;
    }

    public bool IsOpen { get; private set; }
    public CollectionPickerRequest? CurrentRequest { get; private set; }

    public event Action? StateChanged;

    public void Open(string itemType, Guid itemId, string itemTitle)
    {
        if (!_session.IsAuthenticated)
        {
            _authModal.Open(AuthMode.SignIn, $"Sign in to save \"{itemTitle}\" to your Favorites or custom collections.");
            return;
        }

        CurrentRequest = new CollectionPickerRequest(itemType, itemId, itemTitle);
        IsOpen = true;
        StateChanged?.Invoke();
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;
        CurrentRequest = null;
        StateChanged?.Invoke();
    }
}
