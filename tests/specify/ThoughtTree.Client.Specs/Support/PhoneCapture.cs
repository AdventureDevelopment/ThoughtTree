using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const int TopPartOfTheScreen = 4;

    public async Task TapCaptureAsync() => await this.TapThenWaitForNextFrameAsync(this.page.GetByTestId(TestIds.CaptureButton));

    public async Task TapCloseInTheCaptureSheetAsync() => await this.TapThenWaitForNextFrameAsync(this.page.GetByTestId(TestIds.CaptureClose));

    public async Task ShouldShowTheCaptureSheetForAsync(string target)
    {
        await Assertions.Expect(this.CaptureSheet()).ToBeVisibleAsync();
        await Assertions.Expect(this.page.GetByTestId(TestIds.CaptureTarget)).ToHaveTextAsync(target);
    }

    public async Task ShouldShowCapturedItemsAsync(params string[] titles) =>
        await Assertions.Expect(this.CaptureSheet().GetByTestId(TestIds.CapturedLine)).ToHaveTextAsync(titles);

    public async Task ShouldTypeInTheCaptureSheetAsync(string text)
    {
        var field = this.CaptureSheet().GetByTestId(TestIds.ItemTitle);
        await Assertions.Expect(field).ToBeFocusedAsync();
        await Assertions.Expect(field).ToHaveValueAsync(text);
    }

    public async Task ShouldShowTheOutlinesMarkOnTheCapturedLineAsync()
    {
        var line = this.CaptureSheet().GetByTestId(TestIds.CapturedLine);
        await Assertions.Expect(line.GetByTestId(TestIds.Mark)).ToBeVisibleAsync();
        await Assertions.Expect(line.GetByTestId(TestIds.BarIcon)).ToHaveCountAsync(0);
    }

    public async Task ShouldShowNoCaptureSheetAsync() => await Assertions.Expect(this.CaptureSheet()).ToHaveCountAsync(0);

    public async Task ShouldAnnounceAsync(string message)
    {
        var shown = this.page.GetByRole(AriaRole.Status).GetByTestId(TestIds.CaptureMessage);
        await Assertions.Expect(shown).ToHaveTextAsync(message);
        await Assertions.Expect(shown).ToBeVisibleAsync();
    }

    public async Task ShouldShowTheMessageAtTheTopAsync()
    {
        var message = await BoxOfAsync(this.page.GetByTestId(TestIds.CaptureMessage));
        var treeName = await BoxOfAsync(this.page.GetByTestId(TestIds.TreeName));
        var viewport = this.page.ViewportSize;
        viewport.ShouldNotBeNull();
        var screenHeight = viewport.Height;
        ((double)message.Y).ShouldBeGreaterThanOrEqualTo(treeName.Y + treeName.Height - SubPixel);
        ((double)message.Y + message.Height).ShouldBeLessThan(screenHeight / TopPartOfTheScreen);
    }

    public async Task ShouldFloatTheCaptureButtonAtTheThumbsCornerAboveAsync(string bar)
    {
        var button = await BoxOfAsync(this.page.GetByTestId(TestIds.CaptureButton));
        var barBox = await BoxOfAsync(this.page.GetByTestId(bar));
        ((double)button.Y + button.Height).ShouldBeLessThanOrEqualTo(barBox.Y + SubPixel);
        ((double)barBox.X + barBox.Width - (button.X + button.Width)).ShouldBeLessThan(button.Width);
    }

    private static async Task<LocatorBoundingBoxResult> BoxOfAsync(ILocator element)
    {
        var box = await element.BoundingBoxAsync();
        box.ShouldNotBeNull("The element is not shown.");
        return box;
    }

    private ILocator CaptureSheet() => this.page.GetByTestId(TestIds.CaptureSheet);
}
