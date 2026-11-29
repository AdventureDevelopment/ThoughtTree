namespace ThoughtTree.Domain.Outline;

/// <summary>Whether an item is live or archived; it is kept in the projection either way (ADR-005, INV-5).</summary>
public enum Lifecycle
{
    Live,
    Archived,
}
