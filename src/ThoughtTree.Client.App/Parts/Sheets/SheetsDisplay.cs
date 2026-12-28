using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

public sealed class SheetsDisplay : IOpenThings
{
    private readonly IState<OpenSheets> state;

    internal SheetsDisplay(IState<OpenSheets> state) => this.state = state;

    public IReadOnlyList<SheetName> FromBottomToTop => this.state.Value.FromBottomToTop;

    IReadOnlyList<OpenThing> IOpenThings.Open => [.. this.FromBottomToTop.Select(AsOpenThing)];

    internal static OpenThing AsOpenThing(SheetName sheet) => OpenThing.Of(sheet.Text);
}
