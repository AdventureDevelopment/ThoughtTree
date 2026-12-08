using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client.Specs.Support;

public sealed class RecordingBrowserPage : IBrowserPage
{
    public int BackSteps { get; private set; }

    public ScrollOffset Offset { get; private set; } = ScrollOffset.Top;

    public int FocusMoves { get; private set; }

    public Task GoBackAsync()
    {
        this.BackSteps++;
        return Task.CompletedTask;
    }

    public Task FocusWithoutRingAsync(ElementReference element)
    {
        this.FocusMoves++;
        return Task.CompletedTask;
    }

    public Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element) => Task.FromResult(this.Offset);

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset)
    {
        this.Offset = offset;
        return Task.CompletedTask;
    }
}
