namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record KnownBlock(PlaceInTheLog Place, LogText Text)
{
    public static KnownBlock? From(StoredBlock stored) => stored.Key.Place() is { } place ? new KnownBlock(place, stored.Text) : null;
}
