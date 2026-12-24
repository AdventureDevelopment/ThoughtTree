using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed class PlacesByDepth
{
    private readonly List<Place> nextPlaces;

    public PlacesByDepth(Place first) => this.nextPlaces = [first];

    public static IReadOnlyList<PlacedItem> Of(ItemId focused, IEnumerable<ReadableItem> items, Func<ItemId> newId)
    {
        var places = new PlacesByDepth(OutlineCommands.FirstChildOf(focused));
        return items.Select(item => places.Placed(newId(), item)).ToList();
    }

    public Place Next(ItemId created, int depth)
    {
        var place = this.nextPlaces[depth];
        this.nextPlaces.RemoveRange(depth, this.nextPlaces.Count - depth);
        this.nextPlaces.Add(place with { After = created });
        this.nextPlaces.Add(OutlineCommands.FirstChildOf(created));
        return place;
    }

    private PlacedItem Placed(ItemId created, ReadableItem item) =>
        new(created, this.Next(created, item.Depth), new Title(item.Title), new Note(item.Note));
}
