namespace ThoughtTree.Domain.Graph;

public enum AnomalyKind
{
    DuplicateCreate,
    UnknownItem,
    UnknownParent,
    UnknownAfter,
    Cycle,
    UnknownEventType,
}
