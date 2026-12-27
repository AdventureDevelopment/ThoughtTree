using Contributions.Domain;

namespace Contributions.App.General;

/// The item somebody writes in, in a pane. The outline needs it for the one row that offers a place. At most one says it.
public interface IWrittenItem
{
    ItemId? In(PaneId pane);
}
