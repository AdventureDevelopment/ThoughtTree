using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneMessages
{
    private const int TopPartOfTheScreen = 4;

    private readonly PageCore core;

    internal PhoneMessages(PageCore core) => this.core = core;

    public async Task ShouldAnnounceAsync(string message)
    {
        var shown = this.core.Page.GetByRole(AriaRole.Status).GetByTestId(TestIds.Message);
        await Assertions.Expect(shown).ToHaveTextAsync(message);
        await Assertions.Expect(shown).ToBeVisibleAsync();
    }

    public async Task ShouldShowNoMessageAsync() => await Assertions.Expect(this.core.Page.GetByTestId(TestIds.Message)).ToHaveCountAsync(0);

    public async Task ShouldShowTheMessageAtTheTopAsync()
    {
        var message = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.Message));
        var treeName = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.TreeName));
        var viewport = this.core.Page.ViewportSize;
        viewport.ShouldNotBeNull();
        var screenHeight = viewport.Height;
        ((double)message.Y).ShouldBeGreaterThanOrEqualTo(treeName.Y + treeName.Height - PageCore.SubPixel);
        ((double)message.Y + message.Height).ShouldBeLessThan(screenHeight / TopPartOfTheScreen);
    }
}
