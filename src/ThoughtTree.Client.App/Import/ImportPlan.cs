using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed record ImportPlan
{
    private const int MostShownInside = 4;

    internal ImportPlan(ImportSource source, IReadOnlyList<ReadableItem> items, IReadOnlyList<DividedText> divided, IReadOnlyList<ListedBranch> listed)
    {
        this.Source = source;
        this.Branch = items;
        this.InFile = new ItemCount(source.Items.Count);
        this.WithNote = new ItemCount(source.Items.Count(item => item.Note.Length > 0));
        this.Imported = new ItemCount(items.Count);
        this.First = ShortTitle.Of(source.Items[0].Title);
        this.FirstInside = source.Items.Where(item => item.Depth == 1).Take(MostShownInside).Select(item => ShortTitle.Of(item.Title)).ToList();
        this.MoreInside = new ItemCount(source.Items.Count(item => item.Depth == 1) - this.FirstInside.Count);
        this.LeftOut = source.LeftOut.Select(detail => detail with { Kind = new DetailKind(ShortTitle.Shorten(detail.Kind.Text)) }).ToList();
        this.Divided = divided;
        this.Listed = listed;
    }

    public ItemCount InFile { get; }

    public ItemCount ItemsRead => this.Source.ItemsRead;

    public ItemCount WithNote { get; }

    public ItemCount Imported { get; }

    public TitleText First { get; }

    public IReadOnlyList<TitleText> FirstInside { get; }

    public ItemCount MoreInside { get; }

    public IReadOnlyList<LeftOutDetail> LeftOut { get; }

    public IReadOnlyList<DividedText> Divided { get; }

    public IReadOnlyList<ListedBranch> Listed { get; }

    public Completeness Completeness => this.Source.Completeness;

    internal ImportSource Source { get; }

    internal IReadOnlyList<ReadableItem> Branch { get; }

    public bool HasReport() =>
        this.LeftOut.Count + this.Divided.Count + this.Listed.Count > 0 || this.Completeness switch
        {
            Completeness.Damaged => true,
            Completeness.Whole => false,
        };

    public override string ToString() =>
        $"Plan of {this.Imported.Value} items, {this.LeftOut.Count} kinds left out, {this.Divided.Count} texts divided, {this.Listed.Count} branches listed, {this.Completeness}";

    internal ItemCount WithReport() => this.HasReport() ? new(this.Imported.Value + 1) : this.Imported;
}
