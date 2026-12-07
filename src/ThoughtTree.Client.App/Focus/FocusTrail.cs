using System.Collections.Immutable;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed class FocusTrail
{
    private readonly TreeInMemory tree;
    private ImmutableList<FocusedItem> pages = [];

    public FocusTrail(TreeInMemory tree) => this.tree = tree;

    public FocusedItem? Current => this.pages.IsEmpty ? null : this.pages[^1];

    public int Depth => this.pages.Count;

    public Writing Writing => this.Current?.Writing ?? Writing.Nothing;

    public void Open(ItemId item, ScrollOffset returnScroll) =>
        this.pages = this.pages.Add(FocusedItem.ReadyToWrite(this.tree.Tree.Get(item), returnScroll));

    public void Show(Item item)
    {
        this.SaveWriting();
        this.pages = this.pages.Add(FocusedItem.Shown(item));
    }

    public int? PagesAbove(ItemId item) => this.pages.FindIndex(page => page.Item == item) is var index and >= 0 ? this.Depth - index - 1 : null;

    public FocusedItem Leave(int count)
    {
        this.SaveWriting();
        var left = this.pages[^count];
        this.pages = this.pages.RemoveRange(this.Depth - count, count);
        return left;
    }

    public void StartWriting(Writing field) => this.Update(focused => focused with { Writing = field });

    public void LeaveWriting(Writing field)
    {
        if (this.Current is { } focused && focused.Writing == field && !focused.IsAskingAboutPaste())
        {
            this.SaveWriting();
        }
    }

    public TitleEntry WriteHeading(TitleText draft)
    {
        var typed = TypedTitle.Of(draft);
        switch (typed.Entry)
        {
            case TitleEntry.Typing:
                this.Update(focused => focused with { Heading = typed.Text });
                break;
            case TitleEntry.Confirmed:
                this.Update(focused => focused with { Heading = typed.Text, HeadingRevision = focused.HeadingRevision.Next() });
                this.SaveWriting();
                break;
        }

        return typed.Entry;
    }

    public void CancelHeading() =>
        this.Update(focused => focused with { Heading = TitleText.From(this.tree.Tree.Get(focused.Item).Title), Writing = Writing.Nothing });

    public void PasteIntoNote() => this.Update(focused => focused with { Paste = PendingPaste.Expected });

    public void WriteNote(NoteText draft)
    {
        if (this.Current is not { } focused)
        {
            return;
        }

        var change = TextChange.Between(focused.Note.Text, draft.Text);
        if (focused.Paste == PendingPaste.Expected)
        {
            this.AskAboutHeadingsIn(change, focused with { Note = draft });
        }
        else if (TypedHeading.In(change) is { } heading)
        {
            this.AddInside(focused.Item, heading.NoteAbove, [heading.Item]);
            this.Replace(focused with { Note = heading.NoteAbove.WithEmptyLastLine() });
        }
        else
        {
            this.Replace(focused with { Note = draft });
        }
    }

    public void TurnHeadingsIntoItems()
    {
        if (this.Current is { Paste: AskedPaste asked } focused)
        {
            var note = new NoteText(asked.Change.Before + asked.Headings.Lead.Text + asked.Change.After);
            this.AddInside(focused.Item, note, asked.Headings.Items);
            this.Replace(focused with { Note = note, Paste = PendingPaste.None });
        }
    }

    public void KeepAsOneNote()
    {
        if (this.Current is { Paste: AskedPaste asked } focused)
        {
            var note = new NoteText(asked.Change.Before + PastedHeadings.AsBoldLines(asked.Change.Inserted).Text + asked.Change.After);
            this.Replace(focused with { Note = note, Paste = PendingPaste.None });
        }
    }

    public void SaveWriting()
    {
        if (this.Current is not { } focused || focused.Writing is Writing.Nothing)
        {
            return;
        }

        var item = this.tree.Tree.Get(focused.Item);
        var title = focused.Heading.ToTitle();
        if (title != item.Title)
        {
            this.tree.Rename(item.Id, title);
        }

        var note = focused.Note.WithoutTrailingLineBreaks().ToNote();
        if (note != item.Note)
        {
            this.tree.ChangeNote(item.Id, note);
        }

        this.Replace(focused with { Note = NoteText.From(note), Writing = Writing.Nothing, Paste = PendingPaste.None });
    }

    public FocusPage? Page(Func<ItemId, IReadOnlyList<OutlineNode>> branchOf)
    {
        if (this.Current is not { } focused)
        {
            return null;
        }

        var (question, headings) = focused.Paste is AskedPaste asked
            ? (PasteQuestion.Asked, new ItemCount(asked.Headings.Items.Count))
            : (PasteQuestion.NotAsked, ItemCount.None);
        return new FocusPage(NodeKey.Of(focused.Item), focused.Heading, focused.HeadingRevision, focused.Note, focused.Writing, question, headings, branchOf(focused.Item));
    }

    private void AskAboutHeadingsIn(TextChange change, FocusedItem pasted)
    {
        var headings = PastedHeadings.Of(change.Inserted);
        this.Replace(pasted with { Paste = headings.Items.Count > 0 ? new AskedPaste(change, headings) : PendingPaste.None });
    }

    private void AddInside(ItemId focused, NoteText note, IEnumerable<NewItem> items) =>
        this.tree.ChangeNoteAndCreate(focused, note.ToNote(), PlacesByDepth.Of(focused, items, this.tree.NewItemId));

    private void Update(Func<FocusedItem, FocusedItem> change)
    {
        if (this.Current is { } focused)
        {
            this.Replace(change(focused));
        }
    }

    private void Replace(FocusedItem changed) => this.pages = this.pages.SetItem(this.Depth - 1, changed);
}
