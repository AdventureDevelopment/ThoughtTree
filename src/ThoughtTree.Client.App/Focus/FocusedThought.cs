using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record FocusedThought(ItemId Item, TitleText Heading, NoteText Note, Writing Writing, ScrollOffset ReturnScroll)
{
    public NoteInput Input { get; init; } = NoteInput.Typing;

    public TextChange? Paste { get; init; }

    public FieldRevision HeadingRevision { get; init; } = FieldRevision.First;

    public static FocusedThought On(Item item, ScrollOffset returnScroll) =>
        new(item.Id, TitleText.From(item.Title), NoteText.From(item.Note), Writing.Note, returnScroll);
}
