namespace ThoughtTree.Client.App.Diagnostics;

internal sealed record KnownPage(PlaceInTheLog Place, LogText Text)
{
    public static KnownPage? From(StoredPage stored) => stored.Key.Place() is { } place ? new KnownPage(place, stored.Text) : null;
}
