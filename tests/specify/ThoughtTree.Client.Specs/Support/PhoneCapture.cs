using Microsoft.Playwright;
using Shouldly;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneCapture
{
    private readonly PageCore core;

    internal PhoneCapture(PageCore core) => this.core = core;

    public async Task TapCaptureAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.CaptureButton));

    public async Task TapCloseInTheCaptureSheetAsync() => await this.core.TapThenWaitForNextFrameAsync(this.core.Page.GetByTestId(TestIds.CaptureClose));

    public async Task ShouldShowTheCaptureSheetForAsync(string target)
    {
        await Assertions.Expect(this.CaptureSheet()).ToBeVisibleAsync();
        await Assertions.Expect(this.core.Page.GetByTestId(TestIds.CaptureTarget)).ToHaveTextAsync(target);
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

    public async Task ShouldSitJustAboveTheNoteToolbarInItsCornerAsync()
    {
        var button = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.CaptureButton));
        var toolbar = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.NoteToolbar));
        var gapAbove = toolbar.Y - ((double)button.Y + button.Height);
        gapAbove.ShouldBeInRange(-PageCore.SubPixel, button.Height);
        var gapAtTheEnd = (double)toolbar.X + toolbar.Width - (button.X + button.Width);
        gapAtTheEnd.ShouldBeInRange(-PageCore.SubPixel, button.Width);
        var covered = await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.ButtonsUnderCaptureButton, new { capture = TestIds.CaptureButton, toolbar = TestIds.NoteToolbar });
        covered.ShouldBeEmpty();
    }

    public async Task ShouldShowNoCaptureSheetAsync() => await Assertions.Expect(this.CaptureSheet()).ToHaveCountAsync(0);

    public async Task ShouldFloatTheCaptureButtonAtTheThumbsCornerAboveAsync(string bar)
    {
        var button = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(TestIds.CaptureButton));
        var barBox = await PageCore.BoxOfAsync(this.core.Page.GetByTestId(bar));
        ((double)button.Y + button.Height).ShouldBeLessThanOrEqualTo(barBox.Y + PageCore.SubPixel);
        ((double)barBox.X + barBox.Width - (button.X + button.Width)).ShouldBeLessThan(button.Width);
    }

    private ILocator CaptureSheet() => this.core.Page.GetByTestId(TestIds.CaptureSheet);
}
