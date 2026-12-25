using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class LogStore : ILogStore
{
    private const string ModulePath = "./js/log-store.js";

    private const string Read = "read";

    private const string Write = "write";

    private const string SwitchedOn = "on";

    private const string SwitchedOff = "off";

    private readonly JavaScriptModule module;

    public LogStore(IJSRuntime javaScript, ILogger<LogStore> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<StoredLog> ReadAsync() =>
        await this.module.ResultOfAsync<KeptLog?>(Read, null) is { } kept
            ? new StoredLog([.. kept.Pages.Select(page => new StoredPage(new LogPageKey(page.Key), new LogText(page.Text)))], kept.Keeping == SwitchedOn ? LogKeeping.On : LogKeeping.Off, LogStorage.Kept)
            : StoredLog.NotKept;

    public async Task<LogStorage> WriteAsync(LogChange change)
    {
        var written = change.Written.Select(page => new KeptPage(page.Key.Text, page.Text.Text)).ToArray();
        var dropped = change.Dropped.Select(key => key.Text).ToArray();
        return await this.module.TryCallAsync(Write, new { written, dropped, keeping = WordOf(change.Keeping) }) ? LogStorage.Kept : LogStorage.NotKept;
    }

    private static string WordOf(LogKeeping keeping) => keeping switch
    {
        LogKeeping.On => SwitchedOn,
        LogKeeping.Starting or LogKeeping.Off or LogKeeping.Always => SwitchedOff,
    };

    private sealed record KeptLog(string? Keeping, KeptPage[] Pages);

    private sealed record KeptPage(string Key, string Text);
}
