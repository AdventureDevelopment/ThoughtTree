using Microsoft.JSInterop;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Adapters;

public sealed class BrowserPage : IPage, IDisposable
{
    private static readonly TimeSpan TimeForTheKeyboard = TimeSpan.FromSeconds(1);

    private readonly PageScript script;

    private readonly TimeProvider clock;

    private readonly DotNetObjectReference<BrowserPage> self;

    public BrowserPage(PageScript script, TimeProvider clock)
    {
        this.script = script;
        this.clock = clock;
        this.self = DotNetObjectReference.Create(this);
        _ = script.Tell("watchPage", this.self);
    }

    public event Action? WentToBackground;

    public event Action? CameBack;

    public event Action? KeyboardOpened;

    public Task Drawn() => this.script.AskAndWait<bool>("drawn");

    public async Task<KeyboardAnswer> ReopenKeyboard()
    {
        if (!await this.script.Ask<bool>("askForKeyboard").ConfigureAwait(true))
        {
            return KeyboardAnswer.NotNeeded;
        }

        await Task.Delay(TimeForTheKeyboard, this.clock).ConfigureAwait(true);
        return await this.script.Ask<bool>("isKeyboardOpen").ConfigureAwait(true) ? KeyboardAnswer.Open : KeyboardAnswer.Refused;
    }

    [JSInvokable]
    public void ReportHidden() => this.WentToBackground?.Invoke();

    [JSInvokable]
    public void ReportShown() => this.CameBack?.Invoke();

    [JSInvokable]
    public void ReportKeyboardOpened() => this.KeyboardOpened?.Invoke();

    public void Dispose() => this.self.Dispose();
}
