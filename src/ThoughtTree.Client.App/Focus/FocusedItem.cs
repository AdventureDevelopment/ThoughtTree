using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record FocusedItem(ItemId Item, TitleText Title, NoteText Note, ScrollOffset ReturnScroll)
{
    public FieldRevision TitleRevision { get; init; } = FieldRevision.First;

    public static FocusedItem Of(Item item, ScrollOffset returnScroll) =>
        new(item.Id, TitleText.From(item.Title), NoteText.From(item.Note), returnScroll);
}
