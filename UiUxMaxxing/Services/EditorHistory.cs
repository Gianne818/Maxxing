using UiUxMaxxing.Models;

namespace UiUxMaxxing.Services;

public sealed record EditorSnapshot(
    DesignConfig Config,
    string TemplateKey,
    bool BlockBuilderMode,
    string? SelectedBlockId,
    string? ActiveBlockPreset);

/// <summary>
/// Bounded undo/redo history stack for the Design Editor with coalescing for rapid typing/slider edits.
/// </summary>
public sealed class EditorHistory
{
    private readonly int _maxEntries;
    private readonly LinkedList<EditorSnapshot> _undo = new();
    private readonly Stack<EditorSnapshot> _redo = new();

    private string? _lastCoalesceKey;
    private DateTimeOffset _lastCoalesceAt;

    public EditorHistory(int maxEntries = 50)
    {
        _maxEntries = Math.Max(1, maxEntries);
    }

    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;
    public int UndoCount => _undo.Count;
    public int RedoCount => _redo.Count;

    public void Push(EditorSnapshot snapshot)
    {
        _lastCoalesceKey = null;
        PushInternal(Clone(snapshot));
    }

    public void PushCoalesced(EditorSnapshot snapshotBeforeEdit, string key, TimeSpan? window = null, DateTimeOffset? now = null)
    {
        var timestamp = now ?? DateTimeOffset.UtcNow;
        var span = window ?? TimeSpan.FromMilliseconds(800);

        if (string.Equals(_lastCoalesceKey, key, StringComparison.Ordinal)
            && timestamp - _lastCoalesceAt <= span
            && _undo.Count > 0)
        {
            _lastCoalesceAt = timestamp;
            _redo.Clear();
            return;
        }

        _lastCoalesceKey = key;
        _lastCoalesceAt = timestamp;
        PushInternal(Clone(snapshotBeforeEdit));
    }

    public EditorSnapshot? Undo(EditorSnapshot current)
    {
        if (_undo.Count == 0)
        {
            return null;
        }

        _lastCoalesceKey = null;
        var previous = _undo.Last!.Value;
        _undo.RemoveLast();
        _redo.Push(Clone(current));
        return Clone(previous);
    }

    public EditorSnapshot? Redo(EditorSnapshot current)
    {
        if (_redo.Count == 0)
        {
            return null;
        }

        _lastCoalesceKey = null;
        var next = _redo.Pop();
        PushInternal(Clone(current), clearRedo: false);
        return Clone(next);
    }

    public void Clear()
    {
        _undo.Clear();
        _redo.Clear();
        _lastCoalesceKey = null;
    }

    private void PushInternal(EditorSnapshot cloned, bool clearRedo = true)
    {
        _undo.AddLast(cloned);
        while (_undo.Count > _maxEntries)
        {
            _undo.RemoveFirst();
        }

        if (clearRedo)
        {
            _redo.Clear();
        }
    }

    private static EditorSnapshot Clone(EditorSnapshot src) =>
        src with { Config = EditorService.CloneConfig(src.Config) };
}
