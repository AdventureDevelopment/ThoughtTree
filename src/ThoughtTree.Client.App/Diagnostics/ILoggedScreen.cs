namespace ThoughtTree.Client.App.Diagnostics;

public interface ILoggedScreen
{
    public AppLogSheet? OpenSheet { get; }

    public LogCount ShownRows();

    public LogLine DescribeTheTree();

    public void Show(AppLogSheet sheet);

    public void TellThatTheLogWasCopied();
}
