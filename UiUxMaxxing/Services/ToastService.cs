namespace UiUxMaxxing.Services;

public sealed record ToastMessage(Guid Id, string Text, string Kind = "info");

public sealed class ToastService
{
    private readonly object _sync = new();
    private readonly List<ToastMessage> _messages = [];
    private readonly HashSet<Guid> _paused = [];

    public IReadOnlyList<ToastMessage> Messages
    {
        get
        {
            lock (_sync)
            {
                return _messages.ToArray();
            }
        }
    }

    public event Action? OnChange;

    public void Show(string text, string kind = "info")
    {
        var msg = new ToastMessage(Guid.NewGuid(), text, kind);
        lock (_sync)
        {
            _messages.Add(msg);
        }
        OnChange?.Invoke();

        _ = Task.Run(async () =>
        {
            var elapsedMs = 0;
            const int stepMs = 200;
            while (elapsedMs < 3200)
            {
                await Task.Delay(stepMs);
                lock (_sync)
                {
                    if (!_messages.Any(m => m.Id == msg.Id))
                    {
                        return;
                    }
                    if (!_paused.Contains(msg.Id))
                    {
                        elapsedMs += stepMs;
                    }
                }
            }
            Dismiss(msg.Id);
        });
    }

    public void Pause(Guid id)
    {
        lock (_sync)
        {
            _paused.Add(id);
        }
    }

    public void Resume(Guid id)
    {
        lock (_sync)
        {
            _paused.Remove(id);
        }
    }

    public void Dismiss(Guid id)
    {
        bool changed;
        lock (_sync)
        {
            _paused.Remove(id);
            changed = _messages.RemoveAll(m => m.Id == id) > 0;
        }
        if (changed)
        {
            OnChange?.Invoke();
        }
    }
}
