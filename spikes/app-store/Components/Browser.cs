using System.Text.Json;
using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;
using Microsoft.JSInterop;

namespace AppStore.Components;

/// The pretend device in the browser: IndexedDB for the tree's log and the slices, a pretend file that takes a moment.
public sealed class Browser(IJSRuntime js) : ITreeLog, ISliceStorage, IPretendFile, IPace, IIds
{
    private readonly IJSRuntime js = js;

    public async Task<IReadOnlyList<TreeEvent>> Load()
    {
        var saved = await this.js.InvokeAsync<string[]>("deviceStore.loadLog");
        if (saved.Length > 0)
        {
            return [.. saved.SelectMany(batch => JsonSerializer.Deserialize(batch, SavedJson.Default.ListTreeEvent)!)];
        }

        IReadOnlyList<TreeEvent> seed = Seed(5);
        await this.Append(seed);
        return seed;
    }

    public Task Append(IReadOnlyList<TreeEvent> events) =>
        this.js.InvokeVoidAsync("deviceStore.appendLog", JsonSerializer.Serialize([.. events], SavedJson.Default.ListTreeEvent)).AsTask();

    public Task<string?> Load(string key) => this.js.InvokeAsync<string?>("deviceStore.loadSlice", key).AsTask();

    public Task Save(string key, string content) => this.js.InvokeVoidAsync("deviceStore.saveSlice", key, content).AsTask();

    public async Task<int> Read()
    {
        await Task.Delay(700);
        return 5000;
    }

    public Task NextTurn() => Task.Delay(100);

    public ItemId NextItem() => new(Guid.NewGuid().ToString("N"));

    public ActionId NextAction() => new(Guid.NewGuid().ToString("N"));

    public Ports Ports() => new(new TreeStore(this), this, this, this, this);

    public static List<TreeEvent> Seed(int items) =>
        [.. Enumerable.Range(1, items).Select(number => new Created(new("seed"), new($"seed-{number}"), $"Thought {number}", null))];

    public static void ArchiveElsewhere(IRunningApp app)
    {
        var rows = app.View.Left.Rows;
        var item = (rows.FirstOrDefault(row => row.Ticked) ?? rows[0]).Item;
        _ = app.Tree.Write(Origin.OtherDevice, _ => [new Archived(new("elsewhere"), item)]);
    }
}

/// For the measurement: storage that answers at once, so only the app's own work is timed.
public sealed class Memory(int items) : ITreeLog, ISliceStorage, IPretendFile, IPace, IIds
{
    private readonly int items = items;
    private int last;

    public Task<IReadOnlyList<TreeEvent>> Load() => Task.FromResult<IReadOnlyList<TreeEvent>>(Browser.Seed(this.items));

    public Task Append(IReadOnlyList<TreeEvent> events) => Task.CompletedTask;

    public Task<string?> Load(string key) => Task.FromResult<string?>(null);

    public Task Save(string key, string content) => Task.CompletedTask;

    public Task<int> Read() => Task.FromResult(5000);

    public Task NextTurn() => Task.CompletedTask;

    public ItemId NextItem() => new($"new-{++this.last}");

    public ActionId NextAction() => new($"action-{++this.last}");

    public Ports Ports() => new(new TreeStore(this), this, this, this, this);
}
