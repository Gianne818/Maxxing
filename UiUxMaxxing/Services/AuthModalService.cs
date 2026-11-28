using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

public sealed class AuthModalService
{
    public bool IsOpen { get; private set; }
    public AuthMode InitialMode { get; private set; } = AuthMode.SignIn;
    public string? ReasonMessage { get; private set; }

    public event Action? StateChanged;

    public void Open(AuthMode mode = AuthMode.SignIn, string? reason = null)
    {
        InitialMode = mode;
        ReasonMessage = reason;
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
        ReasonMessage = null;
        StateChanged?.Invoke();
    }
}
