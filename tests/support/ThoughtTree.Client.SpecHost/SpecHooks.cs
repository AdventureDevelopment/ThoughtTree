using Microsoft.JSInterop;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecHooks
{
    private const string Attach = "specHost.attach";

    private readonly SpecRun run;

    private SpecHooks(SpecRun run)
    {
        this.run = run;
    }

    public static async Task AttachAsync(IJSRuntime browser, SpecRun run)
    {
        try
        {
            await browser.InvokeVoidAsync(Attach, DotNetObjectReference.Create(new SpecHooks(run))).ConfigureAwait(false);
        }
        catch (JSException missing)
        {
            throw SpecPageScript.Missing(missing);
        }
    }

    [JSInvokable]
    public static async Task YieldToTheApp() => await Task.Yield();

    [JSInvokable]
    public void StartAgainWith(LoadedState state) => this.run.StartAgainWith(state);

    [JSInvokable]
    public void AdvanceTime(double seconds) => this.run.Clock.Advance(TimeSpan.FromSeconds(seconds));

    [JSInvokable]
    public void LetTimePassWithEachLook(double seconds) => this.run.Clock.AutoAdvanceAmount = TimeSpan.FromSeconds(seconds);

    [JSInvokable]
    public DateTimeOffset Now() => this.run.Clock.GetUtcNow();
}
