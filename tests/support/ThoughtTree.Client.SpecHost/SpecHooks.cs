using Microsoft.JSInterop;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecHooks
{
    private const string Attach = "specHost.attach";

    private readonly SpecClock clock;

    private SpecHooks(SpecClock clock)
    {
        this.clock = clock;
    }

    public static async Task AttachAsync(IJSRuntime browser, SpecClock clock)
    {
        try
        {
            await browser.InvokeVoidAsync(Attach, DotNetObjectReference.Create(new SpecHooks(clock))).ConfigureAwait(false);
        }
        catch (JSException missing)
        {
            throw SpecPageScript.Missing(missing);
        }
    }

    [JSInvokable]
    public static async Task YieldToTheApp() => await Task.Yield();

    [JSInvokable]
    public void AdvanceTime(double seconds) => this.clock.Advance(TimeSpan.FromSeconds(seconds));

    [JSInvokable]
    public DateTimeOffset Now() => this.clock.GetUtcNow();
}
