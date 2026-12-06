namespace ThoughtTree.Domain.Outline;

public sealed record Anomaly(AnomalyKind Kind, EventId EventId, ItemId? ItemId);
