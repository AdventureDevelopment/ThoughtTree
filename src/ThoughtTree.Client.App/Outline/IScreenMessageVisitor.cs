using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Outline;

public interface IScreenMessageVisitor<out TResult>
{
    public TResult Visit(CaptureMessage message);

    public TResult Visit(MoveMessage message);

    public TResult Visit(ExportMessage message);

    public TResult Visit(NotSavedMessage message);

    public TResult Visit(ImportMessage message);

    public TResult Visit(LogCopiedMessage message);
}
