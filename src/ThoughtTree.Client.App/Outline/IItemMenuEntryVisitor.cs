using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.App.Outline;

public interface IItemMenuEntryVisitor<out TResult>
{
    public TResult VisitFocus();

    public TResult VisitOpenLink(LinkTarget target);

    public TResult VisitExport();

    public TResult VisitImport();
}
