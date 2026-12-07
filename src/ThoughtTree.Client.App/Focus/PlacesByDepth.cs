using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed class PlacesByDepth
{
    private readonly List<Place> nextPlaces;

    public PlacesByDepth(ItemId focused) => this.nextPlaces = [OutlineCommands.FirstChildOf(focused)];

    public static IReadOnlyList<PlacedItem> Of(ItemId focused, IEnumerable<NewItem> items, Func<ItemId> newId)
    {
        var places = new PlacesByDepth(focused);
        return items.Select(item => places.Place(newId(), item)).ToList();
    }

    private PlacedItem Place(ItemId created, NewItem item)
    {
        var place = this.nextPlaces[item.Depth];
        this.nextPlaces.RemoveRange(item.Depth, this.nextPlaces.Count - item.Depth);
        this.nextPlaces.Add(place with { After = created });
        this.nextPlaces.Add(OutlineCommands.FirstChildOf(created));
        return new PlacedItem(created, place, item.Title.ToTitle(), item.Note.ToNote());
    }
}
