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

    public void Open(ItemId item, ScrollOffset returnScroll) =>
        this.pages = this.pages.Add(FocusedItem.Of(this.tree.Tree.Get(item), returnScroll));

    public int? PagesAbove(ItemId item) => this.pages.FindIndex(page => page.Item == item) is var index and >= 0 ? this.Depth - index - 1 : null;

    public FocusedItem Leave(int count)
    {
        var left = this.pages[^count];
        this.pages = this.pages.RemoveRange(this.Depth - count, count);
        return left;
    }

    public TitleEntry WriteTitle(TitleText draft)
    {
        var typed = TypedTitle.Of(draft);
        switch (typed.Entry)
        {
            case TitleEntry.Typing:
                this.Update(focused => focused with { Title = typed.Text });
                break;
            case TitleEntry.Confirmed:
                this.Update(focused => focused with { Title = typed.Text, TitleRevision = focused.TitleRevision.Next() });
                break;
        }

        return typed.Entry;
    }

    public void CancelTitle() =>
        this.Update(focused => focused with { Title = TitleText.From(this.tree.Tree.Get(focused.Item).Title) });

    public PendingPaste WriteNote(NoteText draft, PendingPaste paste)
    {
        if (this.Current is not { } focused)
        {
            return paste;
        }

        var change = TextChange.Between(focused.Note.Text, draft.Text);
        if (paste == PendingPaste.Expected)
        {
            this.Replace(focused with { Note = draft });
            return AskAboutHeadingsIn(change);
        }

        if (TypedHeading.In(change) is { } heading)
        {
            this.AddInside(focused.Item, heading.NoteAbove, [heading.Item]);
            this.Replace(focused with { Note = heading.NoteAbove.WithEmptyLastLine() });
        }
        else
        {
            this.Replace(focused with { Note = draft });
        }

        return paste;
    }

    public void TurnHeadingsIntoItems(AskedPaste asked)
    {
        if (this.Current is { } focused)
        {
            var note = new NoteText(asked.Change.Before + asked.Headings.Lead.Text + asked.Change.After);
            this.AddInside(focused.Item, note, asked.Headings.Items);
            this.Replace(focused with { Note = note });
        }
    }

    public void KeepAsOneNote(AskedPaste asked)
    {
        if (this.Current is { } focused)
        {
            var note = new NoteText(asked.Change.Before + PastedHeadings.AsBoldLines(asked.Change.Inserted).Text + asked.Change.After);
            this.Replace(focused with { Note = note });
        }
    }

    public void Save()
    {
        if (this.Current is not { } focused)
        {
            return;
        }

        var item = this.tree.Tree.Get(focused.Item);
        var title = focused.Title.ToTitle();
        if (title != item.Title)
        {
            this.tree.Rename(item.Id, title);
        }

        var note = focused.Note.WithoutTrailingLineBreaks().ToNote();
        if (note != item.Note)
        {
            this.tree.ChangeNote(item.Id, note);
        }

        this.Replace(focused with { Note = NoteText.From(note) });
    }

    public FocusView? Page(Func<ItemId, IReadOnlyList<OutlineNode>> branchOf, Writing writing, PendingPaste paste)
    {
        if (this.Current is not { } focused)
        {
            return null;
        }

        var (question, headings) = paste is AskedPaste asked
            ? (PasteQuestion.Asked, new ItemCount(asked.Headings.Items.Count))
            : (PasteQuestion.NotAsked, ItemCount.None);
        return new FocusView(NodeKey.Of(focused.Item), focused.Title, focused.TitleRevision, focused.Note, writing, question, headings, branchOf(focused.Item));
    }

    private static PendingPaste AskAboutHeadingsIn(TextChange change)
    {
        var headings = PastedHeadings.Of(change.Inserted);
        return headings.Items.Count > 0 ? new AskedPaste(change, headings) : PendingPaste.None;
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
