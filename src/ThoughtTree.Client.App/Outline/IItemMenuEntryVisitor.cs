using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Outline;

public interface IItemMenuEntryVisitor<out TResult>
{
    public TResult VisitFocus();

    public TResult VisitOpenLink(LinkTarget target);

    public TResult VisitOffered(IUserCommand command);

    public TResult VisitImport();
}
