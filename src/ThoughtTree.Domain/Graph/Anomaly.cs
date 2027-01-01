namespace ThoughtTree.Domain.Graph;

public sealed record Anomaly(AnomalyKind Kind, EventId EventId, ItemId? ItemId);
