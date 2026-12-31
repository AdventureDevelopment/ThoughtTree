using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IHandOutEventLogChanges
{
    public void HandOut(EventLogChange change);
}
