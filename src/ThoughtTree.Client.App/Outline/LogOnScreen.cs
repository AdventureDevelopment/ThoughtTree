using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Outline;

public sealed class LogOnScreen : ILoggedScreen
{
    private readonly OutlineScreen screen;

    public LogOnScreen(OutlineScreen screen) => this.screen = screen;

    public AppLogSheet? OpenSheet => this.screen.AppLogSheet;

    public LogCount ShownRows() => this.screen.ShownRows().ForTheLog();

    public LogLine DescribeTheTree() => TreeLines.Of(this.screen.Shape());

    public void Show(AppLogSheet sheet) => this.screen.Show(sheet);

    public void TellThatTheLogWasCopied() => this.screen.TellThatTheLogWasCopied();
}
