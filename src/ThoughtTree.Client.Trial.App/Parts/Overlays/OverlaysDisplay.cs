using Fluxor;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Overlays;

public sealed class OverlaysDisplay(IState<OpenSheets> openSheets, IState<OpenLine> openLine) : Display<SheetShown>
{
    private readonly IState<OpenSheets> openSheets = openSheets;

    private readonly IState<OpenLine> openLine = openLine;

    protected override SheetShown WorkOut() => new(this.openLine.Value.Line is null ? this.openSheets.Value.First : null);
}
