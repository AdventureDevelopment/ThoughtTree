using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IEventLogFollower
{
    public void Follow(Projector log);
}
