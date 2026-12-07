using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record FocusedItem(ItemId Item, TitleText Title, NoteText Note, Writing Writing, ScrollOffset ReturnScroll)
{
    public PendingPaste Paste { get; init; } = PendingPaste.None;

    public FieldRevision TitleRevision { get; init; } = FieldRevision.First;

    public static FocusedItem ReadyToWrite(Item item, ScrollOffset returnScroll) =>
        new(item.Id, TitleText.From(item.Title), NoteText.From(item.Note), Writing.Note, returnScroll);

    public static FocusedItem Shown(Item item) =>
        new(item.Id, TitleText.From(item.Title), NoteText.From(item.Note), Writing.Nothing, ScrollOffset.Top);

    public bool IsAskingAboutPaste() => this.Paste is AskedPaste;
}
