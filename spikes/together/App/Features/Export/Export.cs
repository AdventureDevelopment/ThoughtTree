using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Export;

/// Here only as something that has a sheet.
public sealed record ExportAsked(Target Target) : IOpensOverlay
{
    public const string Export = "export";

    public OpenedName Name => new(Export);

    public PaneId Pane => this.Target.Pane;

    public string Contents => Export;

    public WantedBy By => WantedBy.User;
}

public sealed record ExportState(IReadOnlyList<ItemId> Items);

public sealed class ExportFeature : Feature<ExportState>
{
    public override string GetName() => "export";

    protected override ExportState GetInitialState() => new([]);
}

public static class ExportReducers
{
    [ReducerMethod]
    public static ExportState On(ExportState state, ExportAsked asked) => new(asked.Target.Items);
}

public sealed class ExportOffer : ICommandOffer
{
    public string Name => "export";

    public string Text => "Export";

    public Reach Reach => Reach.SeveralItems;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Any(tree.Shows);

    public object For(Target target) => new ExportAsked(target);
}

public sealed class ExportDisplay(IState<ExportState> export, TreeStore tree)
{
    private readonly IState<ExportState> export = export;
    private readonly TreeStore tree = tree;

    public string Text => string.Join(", ", this.export.Value.Items.Select(this.tree.Tree.Find).OfType<Item>().Select(item => item.Title));
}
