using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.General;

internal interface ITreeWriting
{
    public void Write(Func<Stamp, TreeEvent> command);
}
