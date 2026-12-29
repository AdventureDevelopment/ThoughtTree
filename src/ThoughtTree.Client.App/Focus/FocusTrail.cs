using System.Collections.Immutable;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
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

    public void WriteNote(NoteText draft)
    {
        if (this.Current is not { } focused)
        {
            return;
        }

        if (TypedHeading.In(TextChange.Between(focused.Note.Text, draft.Text)) is { } heading)
        {
            this.AddInside(focused.Item, heading.NoteAbove, [heading.Item]);
            this.Replace(focused with { Note = heading.NoteAbove.WithEmptyLastLine() });
        }
        else
        {
            this.Replace(focused with { Note = draft });
        }
    }

    public TextChange? Paste(NoteText draft)
    {
        if (this.Current is not { } focused)
        {
            return null;
        }

        this.Replace(focused with { Note = draft });
        return TextChange.Between(focused.Note.Text, draft.Text);
    }

    public void TurnHeadingsIntoItems(PendingPaste.Asked asked)
    {
        if (this.Current is { } focused)
        {
            var note = new NoteText(asked.Change.Before + asked.Pasted.Lead.Text + asked.Change.After);
            this.AddInside(focused.Item, note, asked.Pasted.Items);
            this.Replace(focused with { Note = note });
        }
    }

    public void KeepAsOneNote(PendingPaste.Asked asked)
    {
        if (this.Current is { } focused)
        {
            var note = new NoteText(asked.Change.Before + PastedHeadings.AsBoldLines(asked.Change.Inserted).Text + asked.Change.After);
            this.Replace(focused with { Note = note });
        }
    }

    public void Save()
    {
        this.SaveKeepingTheDraft();
        this.Update(focused => focused with { Note = NoteText.From(SavedNote(focused)) });
    }

    public void SaveKeepingTheDraft()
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

        var note = SavedNote(focused);
        if (note != item.Note)
        {
            this.tree.ChangeNote(item.Id, note);
        }
    }

    public FocusView? Page(Func<ItemId, IReadOnlyList<OutlineNode>> branchOf, Writing writing, PendingPaste paste)
    {
        if (this.Current is not { } focused)
        {
            return null;
        }

        return new FocusView(NodeKey.Of(focused.Item), focused.Title, focused.TitleRevision, focused.Note, writing, paste.Question, paste.Headings, branchOf(focused.Item));
    }

    private static Note SavedNote(FocusedItem focused) => focused.Note.WithoutTrailingLineBreaks().ToNote();

    private void AddInside(ItemId focused, NoteText note, IEnumerable<ReadableItem> items) =>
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
