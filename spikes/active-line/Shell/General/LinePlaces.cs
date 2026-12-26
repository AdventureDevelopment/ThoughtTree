namespace LineSpike.Shell.General;

/// Which component fills a place, by its name; only the start of the app knows both.
public sealed record LinePlaces(IReadOnlyDictionary<string, Type> Fillings);
