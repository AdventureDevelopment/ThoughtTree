using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Persist;

public interface ISliceStorage
{
    Task<string?> Load(string key);

    Task Save(string key, string content);
}

/// The mark on a slice: under which name and in which version its state is saved.
public sealed record SavedAs(string Key, int Version, JsonTypeInfo Type);

public sealed record SavedSlice(int Version, JsonElement State);

/// Both panes and which of them has the keyboard, as the Fluxor version saves them.
public sealed record SavedPanes(Dictionary<PaneId, PaneState> ByPane, PaneId Keyboard);

public sealed class SavedStates(IReadOnlyDictionary<string, object> states)
{
    private readonly IReadOnlyDictionary<string, object> states = states;

    public TState? Of<TState>(string key)
        where TState : class => this.states.GetValueOrDefault(key) as TState;
}

/// Saves the newest state only: while one save runs, later states replace each other. Nobody waits for it.
public sealed class SliceSaver(ISliceStorage storage)
{
    private readonly ISliceStorage storage = storage;
    private readonly Dictionary<string, (SavedAs As, object State)> waiting = [];
    private bool saving;

    public async Task<SavedStates> Load(IEnumerable<SavedAs> marks)
    {
        var states = new Dictionary<string, object>();
        foreach (var mark in marks)
        {
            if (Read(mark, await this.storage.Load(mark.Key)) is { } state)
            {
                states[mark.Key] = state;
            }
        }

        return new SavedStates(states);
    }

    public async Task Save(SavedAs mark, object state)
    {
        this.waiting[mark.Key] = (mark, state);
        if (this.saving)
        {
            return;
        }

        this.saving = true;
        try
        {
            while (this.waiting.Count > 0)
            {
                var (key, (savedAs, newest)) = this.waiting.First();
                this.waiting.Remove(key);
                await this.storage.Save(key, Write(savedAs, newest));
            }
        }
        finally
        {
            this.saving = false;
        }
    }

    private static string Write(SavedAs mark, object state) =>
        JsonSerializer.Serialize(
            new SavedSlice(mark.Version, JsonSerializer.SerializeToElement(state, mark.Type)),
            SavedJson.Default.SavedSlice);

    private static object? Read(SavedAs mark, string? content)
    {
        if (content is null)
        {
            return null;
        }

        var saved = JsonSerializer.Deserialize(content, SavedJson.Default.SavedSlice);
        return saved?.Version == mark.Version ? saved.State.Deserialize(mark.Type) : null;
    }
}

[JsonSerializable(typeof(SavedSlice))]
[JsonSerializable(typeof(PaneState))]
[JsonSerializable(typeof(SavedPanes))]
[JsonSerializable(typeof(WritingState))]
[JsonSerializable(typeof(KeyboardState))]
[JsonSerializable(typeof(List<TreeEvent>))]
public sealed partial class SavedJson : JsonSerializerContext;
