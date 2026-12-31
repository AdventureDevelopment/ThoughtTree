using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IHandOutStoredEvents
{
    public void HandOut(StoredEvents events);
}
