namespace UiUxMaxxing.Services;

public sealed record ToastMessage(Guid Id, string Text, string Kind = "info");

public sealed class ToastService
{
    private readonly List<ToastMessage> _messages = [];
    public IReadOnlyList<ToastMessage> Messages => _messages;

    public event Action? OnChange;

    public void Show(string text, string kind = "info")
    {
        var msg = new ToastMessage(Guid.NewGuid(), text, kind);
        _messages.Add(msg);
        OnChange?.Invoke();

        _ = Task.Run(async () =>
        {
            await Task.Delay(3200);
            Dismiss(msg.Id);
        });
    }

    public void Dismiss(Guid id)
    {
        var removed = _messages.RemoveAll(m => m.Id == id);
        if (removed > 0)
        {
            OnChange?.Invoke();
        }
    }
}
