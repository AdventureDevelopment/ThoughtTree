using System.Text.Json;
using LineSpike.App.General;
using LineSpike.App.Harness;
using LineSpike.Domain;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace LineSpike.Shell;

/// Not part of the app: which variant runs, and what the browser test makes happen.
public static class Harness
{
    public const string Focused = "travel";

    private static TaskCompletionSource saved = new();

    public static Type Page { get; set; } = default!;

    public static IServiceProvider Services { get; set; } = default!;

    [JSInvokable]
    public static void Hidden() => Services.GetRequiredService<IDispatcher>().Dispatch(new PageHidden());

    [JSInvokable]
    public static void Arrives(string sheet) => Services.GetRequiredService<IDispatcher>().Dispatch(new SheetWanted(sheet, WantedBy.Itself));

    [JSInvokable]
    public static void RenamedElsewhere(string item, string title) => Services.GetRequiredService<TreeStore>().Receive(new Renamed(new(item), title));

    [JSInvokable]
    public static void ArchivedElsewhere(string item) => Services.GetRequiredService<TreeStore>().Receive(new Archived(new(item)));

    [JSInvokable]
    public static void SaveSlowly()
    {
        saved = new TaskCompletionSource();
        Services.GetRequiredService<Memory>().Slowness = saved.Task;
    }

    [JSInvokable]
    public static void SaveNow() => saved.SetResult();

    [JSInvokable]
    public static int Written() => Services.GetRequiredService<Memory>().Written.Count;
}

/// Keeps the log too, so that a reload finds what was saved.
public sealed class LocalStorage(IJSRuntime browser, Memory memory) : IDevice, ITreeLog
{
    private readonly IJSInProcessRuntime browser = (IJSInProcessRuntime)browser;

    private readonly Memory memory = memory;

    IReadOnlyList<TreeEvent> ITreeLog.Load()
    {
        if (this.Load().TryGetValue("log", out var events))
        {
            this.memory.Restore(JsonSerializer.Deserialize<TreeEvent[]>(events)!);
        }

        return ((ITreeLog)this.memory).Load();
    }

    public async Task Append(IReadOnlyList<TreeEvent> events)
    {
        await this.memory.Append(events);
        this.Keep("log", JsonSerializer.Serialize(this.memory.Written));
    }

    public IReadOnlyDictionary<string, string> Load() => this.browser.Invoke<Dictionary<string, string>>("spike.kept");

    public void Keep(string name, string value) => this.browser.InvokeVoid("spike.keep", name, value);
}

/// Unlike the names of the tests, still new after a reload.
public sealed class Names : INames
{
    public ItemId Next() => new(Guid.NewGuid().ToString());
}
