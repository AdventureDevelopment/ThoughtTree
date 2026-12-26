using AppStore.Flux.General;
using AppStore.Flux.Harness;
using AppStore.FluxShell;
using AppStore.FluxShell.Harness;
using AppStore.Own;
using AppStore.Shared;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Microsoft.Extensions.DependencyInjection;

namespace AppStore.Tests;

/// Something that happens only when the test lets it.
public sealed class Gate
{
    private readonly Queue<TaskCompletionSource> held = new();

    public bool Open { get; set; } = true;

    public int Held => this.held.Count;

    public Task Pass()
    {
        if (this.Open)
        {
            return Task.CompletedTask;
        }

        var waiting = new TaskCompletionSource();
        this.held.Enqueue(waiting);
        return waiting.Task;
    }

    public void LetOnePass() => this.held.Dequeue().SetResult();

    public void Release()
    {
        this.Open = true;
        while (this.held.TryDequeue(out var waiting))
        {
            waiting.SetResult();
        }
    }
}

/// One device whose storage outlives the app, so a second app on it is a reload.
public sealed class Device : ITreeLog, ISliceStorage, IPretendFile, IPace, IIds
{
    private readonly List<TreeEvent> log = [];
    private int lastId;

    public Gate TreeSaves { get; } = new();

    public Gate SliceSaves { get; } = new();

    public Gate FileReads { get; } = new();

    public Gate Turns { get; } = new();

    public Dictionary<string, string> Slices { get; } = [];

    public int SliceSaveCount { get; private set; }

    public bool TreeSaveFails { get; set; }

    public bool FileFails { get; set; }

    public IReadOnlyList<TreeEvent> Log => this.log;

    public void Seed(params TreeEvent[] events) => this.log.AddRange(events);

    public Ports Ports() => new(new TreeStore(this), this, this, this, this);

    Task<IReadOnlyList<TreeEvent>> ITreeLog.Load() => Task.FromResult<IReadOnlyList<TreeEvent>>([.. this.log]);

    async Task ITreeLog.Append(IReadOnlyList<TreeEvent> events)
    {
        await this.TreeSaves.Pass();
        if (this.TreeSaveFails)
        {
            throw new IOException("no space");
        }

        this.log.AddRange(events);
    }

    Task<string?> ISliceStorage.Load(string key) => Task.FromResult(this.Slices.GetValueOrDefault(key));

    async Task ISliceStorage.Save(string key, string content)
    {
        await this.SliceSaves.Pass();
        this.SliceSaveCount++;
        this.Slices[key] = content;
    }

    async Task<int> IPretendFile.Read()
    {
        await this.FileReads.Pass();
        return this.FileFails ? throw new IOException("unreadable") : 5000;
    }

    Task IPace.NextTurn() => this.Turns.Pass();

    ItemId IIds.NextItem() => new($"item-{++this.lastId}");

    ActionId IIds.NextAction() => new($"action-{++this.lastId}");
}

public interface IVersion
{
    static abstract IRunningApp On(Device device);
}

public sealed class OwnVersion : IVersion
{
    public static IRunningApp On(Device device) => new OwnApp(device.Ports());
}

public sealed class FluxVersion : IVersion
{
    public static IRunningApp On(Device device) => ServicesOn(device).GetRequiredService<FluxHarness>();

    public static IServiceProvider ServicesOn(Device device, string? without = null) => new ServiceCollection()
        .AddApp(_ => device.Ports(), [.. AppEntries.Parts.Concat(AppEntries.Features).Where(entry => entry.Name != without), new HarnessEntry()])
        .BuildServiceProvider()
        .CreateScope().ServiceProvider
        .WithMiddleware();
}

public static class Reading
{
    public static PaneView Of(this BoardView view, PaneId pane) => pane == PaneId.Left ? view.Left : view.Right;

    public static string[] Titles(this IRunningApp app) => [.. app.View.Left.Rows.Select(row => row.Title)];

    public static string[] Ticks(this IRunningApp app, PaneId pane) => [.. app.View.Of(pane).Rows.Where(row => row.Ticked).Select(row => row.Title)];

    public static ItemId Item(this IRunningApp app, string title) => app.View.Left.Rows.Single(row => row.Title == title).Item;

    public static void Arrives(this IRunningApp app, params TreeEvent[] events) => app.Tree.Write(Origin.OtherDevice, _ => events);
}
