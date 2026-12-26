using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Flux.General;

/// The places the app offers. Who fills them is not written here, nor where they are offered.
public static class PlaceNames
{
    public const string PageTop = "page.top";
    public const string PageStatus = "page.status";
    public const string PageSheet = "page.sheet";
    public const string Sheet = "sheet";
    public const string PaneBar = "pane.bar";
    public const string PaneBody = "pane.body";
    public const string PaneEnd = "pane.end";
    public const string RowStart = "row.start";
    public const string Title = "title";
}

/// What a place hands to whatever fills it.
public sealed record RowPlace(PaneId Pane, ItemId Item);

/// Without an item: the one title this writer has open in the pane.
public sealed record TitlePlace(WriterId Writer, PaneId Pane, ItemId? Item);

public sealed record Filling(string Place, string Name, Type Component);

public sealed class Fillings(IEnumerable<Filling> all)
{
    private readonly ILookup<string, Filling> byPlace = all.ToLookup(filling => filling.Place);

    public IEnumerable<Filling> For(string place) => this.byPlace[place];
}

/// The words for something that finished, brought by whoever reports it.
public sealed record Words(MessageId Name, string One, string Many);
