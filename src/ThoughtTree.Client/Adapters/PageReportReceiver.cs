using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed class PageReportReceiver
{
    private readonly PageLog reports;

    public PageReportReceiver(PageLog reports) => this.reports = reports;

    [JSInvokable]
    public void Arrived(string by, string part, int? row, double waited, bool repeated) =>
        this.reports.Arrived(new UserInput(KindOf(by), PartWords.Of(part), row is { } number ? new RowNumber(number) : null, TimeSpan.FromMilliseconds(waited), repeated ? KeyRepeat.Held : KeyRepeat.First));

    [JSInvokable]
    public void Passed(bool servedByTheBrowser) => this.reports.Passed(servedByTheBrowser ? InputEffect.LeftToTheBrowser : InputEffect.UpToTheApp);

    [JSInvokable]
    public void Edited(string by, string part, double lasted, double? slowest) =>
        this.reports.Edited(KindOf(by), PartWords.Of(part), TimeSpan.FromMilliseconds(lasted), slowest is { } answer ? TimeSpan.FromMilliseconds(answer) : null);

    [JSInvokable]
    public void Scrolled(string by, string part, double lasted, double stutter) =>
        this.reports.Scrolled(KindOf(by), PartWords.Of(part), TimeSpan.FromMilliseconds(lasted), TimeSpan.FromMilliseconds(stutter));

    [JSInvokable]
    public void Turned(bool toLandscape) => this.reports.Turned(toLandscape ? ScreenTurn.Landscape : ScreenTurn.Portrait);

    [JSInvokable]
    public void Closing() => this.reports.Closing();

    [JSInvokable]
    public void Failed(string errorName) => this.reports.Failed(ErrorTypes.OfScript(errorName));

    private static InputKind KindOf(string by) => Enum.Parse<InputKind>(by, ignoreCase: true);
}
