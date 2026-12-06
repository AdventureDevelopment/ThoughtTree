namespace ThoughtTree.Client.Specs.Support;

/// <summary>The app open once in each look of <see cref="Look.ForPullRequests"/>, every step done on all of them (ADR-064).</summary>
public sealed class EveryLook
{
    private readonly IReadOnlyList<(Look Look, Phone Phone)> screens;

    private EveryLook(IReadOnlyList<(Look Look, Phone Phone)> screens) => this.screens = screens;

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser)
    {
        var screens = new List<(Look Look, Phone Phone)>();
        foreach (var look in Look.ForPullRequests)
        {
            screens.Add((look, await Phone.OpenAsync(browser, look)));
        }

        return new EveryLook(screens);
    }

    public async Task DoAsync(Func<Phone, Task> step)
    {
        foreach (var (_, phone) in this.screens)
        {
            await step(phone);
        }
    }

    /// <summary>Saves one screenshot of the state per look; nothing compares them.</summary>
    public async Task SaveScreenshotsAsync(string state)
    {
        foreach (var (look, phone) in this.screens)
        {
            await phone.SaveScreenshotAsync(state, look);
        }
    }

    public async Task CloseAsync() => await this.DoAsync(phone => phone.CloseAsync());
}
