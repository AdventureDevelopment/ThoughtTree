using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public interface IImportTexts
{
    public TitleText ReportTitle { get; }

    public TitleText UnnamedFile { get; }

    public NoteText NestedDeeper { get; }

    public NoteText LeftOut { get; }

    public NoteText Divided { get; }

    public NoteText GoesOnInside(TitleText title);

    public NoteText From(ChosenFileName file);

    public NoteText LeftOutKind(DetailKind kind, ItemCount items);

    public NoteText DividedTitle(TitleText title, ItemCount parts);

    public NoteText DividedNote(TitleText title, ItemCount parts);

    public NoteText Listed(ItemCount items);

    public NoteText ListedIn(TitleText title, ItemCount items);

    public NoteText Damaged(ItemCount items);

    public NoteText AndMore(ItemCount more);
}
