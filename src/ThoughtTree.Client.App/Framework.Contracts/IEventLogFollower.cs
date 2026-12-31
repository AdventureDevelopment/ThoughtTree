using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IEventLogFollower
{
    public void Follow(Projector log);
}
