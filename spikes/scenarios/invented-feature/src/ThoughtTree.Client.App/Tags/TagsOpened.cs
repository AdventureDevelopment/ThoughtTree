using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Tags;

internal sealed record TagsOpened(ItemId Item) : ISheetWanted
{
    public SheetName Sheet => TagsParts.Sheet;
}
