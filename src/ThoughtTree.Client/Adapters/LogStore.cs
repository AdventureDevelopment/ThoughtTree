using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class LogStore : ILogStore
{
    private const string ModulePath = "./js/log-store.js";

    private const string Read = "read";

    private const string Write = "write";

    private const string StartOver = "startOver";

    private const string Choose = "choose";

    private const string SwitchedOn = "on";

    private const string SwitchedOff = "off";

    private readonly JavaScriptModule module;

    public LogStore(IJSRuntime javaScript, ILogger<LogStore> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task<StoredLog> ReadAsync() =>
        await this.module.ResultOfAsync<KeptLog?>(Read, null) is { } kept
            ? new StoredLog([.. kept.Pages.Select(page => new StoredPage(new LogPageKey(page.Key), new LogText(page.Text)))], ChoiceOf(kept.Keeping), LogStorage.Kept)
            : StoredLog.NotKept;

    public async Task<LogWritten> WriteAsync(LogChange change)
    {
        var written = change.Written.Select(page => new KeptPage(page.Key.Text, page.Text.Text)).ToArray();
        var dropped = change.Dropped.Select(key => key.Text).ToArray();
        return await this.module.ResultOfAsync<KeptChoice?>(FunctionFor(change.Earlier), null, new { written, dropped }) is { } kept
            ? new LogWritten(LogStorage.Kept, ChoiceOf(kept.Keeping))
            : LogWritten.NotKept;
    }

    public async Task<LogStorage> ChooseAsync(LogChoice choice) =>
        await this.module.TryCallAsync(Choose, WordOf(choice)) ? LogStorage.Kept : LogStorage.NotKept;

    private static string FunctionFor(EarlierPages earlier) => earlier switch
    {
        EarlierPages.Stay => Write,
        EarlierPages.Go => StartOver,
    };

    private static LogChoice ChoiceOf(string? kept) => kept == SwitchedOn ? LogChoice.On : LogChoice.Off;

    private static string WordOf(LogChoice choice) => choice switch
    {
        LogChoice.On => SwitchedOn,
        LogChoice.Off => SwitchedOff,
    };

    private sealed record KeptChoice(string? Keeping);

    private sealed record KeptLog(string? Keeping, KeptPage[] Pages);

    private sealed record KeptPage(string Key, string Text);
}
