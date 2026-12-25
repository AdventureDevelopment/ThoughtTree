using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class PageReportReceiver
{
    private readonly PageLog reports;

    public PageReportReceiver(PageLog reports) => this.reports = reports;

    [JSInvokable]
    public void Arrived(InputReport input) =>
        this.reports.Arrived(new UserInput(input.Kind(), PartWords.Of(input.Part), input.Row is { } row ? new RowNumber(row) : null, TimeSpan.FromMilliseconds(input.Waited), input.Repeated ? KeyRepeat.Held : KeyRepeat.First));

    [JSInvokable]
    public void Passed(bool servedByTheBrowser) => this.reports.Passed(servedByTheBrowser ? InputEffect.LeftToTheBrowser : InputEffect.UpToTheApp);

    [JSInvokable]
    public void Edited(LongInputReport edit) =>
        this.reports.Edited(edit.Kind(), PartWords.Of(edit.Part), TimeSpan.FromMilliseconds(edit.Lasted), edit.Slowest is { } slowest ? TimeSpan.FromMilliseconds(slowest) : null);

    [JSInvokable]
    public void Scrolled(LongInputReport scroll) =>
        this.reports.Scrolled(scroll.Kind(), PartWords.Of(scroll.Part), TimeSpan.FromMilliseconds(scroll.Lasted), TimeSpan.FromMilliseconds(scroll.Stutter ?? 0));

    [JSInvokable]
    public void Turned(bool toLandscape) => this.reports.Turned(toLandscape ? ScreenTurn.Landscape : ScreenTurn.Portrait);

    [JSInvokable]
    public void Closing() => this.reports.Closing();

    [JSInvokable]
    public void Failed(string errorName) => this.reports.Failed(ErrorTypes.OfScript(errorName));
}
