namespace ThoughtTree.Domain.Outline;

public enum AnomalyKind
{
    DuplicateCreate,
    UnknownItem,
    UnknownParent,
    UnknownAfter,
    Cycle,
    UnknownEventType,
}
