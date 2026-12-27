using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed record Line
{
    private Line(PaneName pane, ItemId item, Place place, Title before)
    {
        this.Pane = pane;
        this.Item = item;
        this.Place = place;
        this.Before = before;
        this.Draft = new DraftText(before.Text);
    }

    public PaneName Pane { get; }

    public ItemId Item { get; }

    public Place Place { get; }

    public Title Before { get; private init; }

    public DraftText Draft { get; private init; }

    public LineName Name => new(this.Item.Value);

    private Title Title => this.Draft.IsBlank() ? Title.Empty : new Title(this.Draft.Text);

    public static Line On(PaneName pane, Tree tree, ItemId item) => new(pane, item, Place.Of(tree, item), tree.Get(item).Title);

    public static Line Below(PaneName pane, Tree tree, ItemId item, ItemId newItem) =>
        new(pane, newItem, OutlineCommands.Below(tree, item), Title.Empty);

    public Line Typed(DraftText text) => this with { Draft = text };

    public Line Continued() => this with { Before = this.Title };

    public bool IsEmptyAndNewIn(Tree tree) => tree.Find(this.Item) is null && this.Title == Title.Empty;

    public bool ChangesNothingIn(Tree tree) => tree.Find(this.Item) is null ? this.Title == Title.Empty : this.Title == this.Before;

    public TreeEvent ChangeOf(Tree tree, Stamp stamp) => tree.Find(this.Item) is null
        ? OutlineCommands.Create(stamp, this.Item, this.Place, this.Title)
        : OutlineCommands.Rename(stamp, this.Item, this.Title);

    public bool ShowsIn(Tree tree) => tree.Find(this.Item) is null
        ? this.Place.Parent is not { } parent || Shows(tree, parent)
        : Shows(tree, this.Item);

    public override string ToString() => $"Line {this.Name.Value}";

    internal static bool Shows(Tree tree, ItemId item) =>
        tree.Find(item) is { } found && tree.ChildrenOf(found.Parent).Contains(item) && (found.Parent is not { } parent || Shows(tree, parent));
}
