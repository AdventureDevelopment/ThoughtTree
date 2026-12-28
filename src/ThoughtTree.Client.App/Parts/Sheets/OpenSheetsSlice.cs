using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed class OpenSheetsSlice : Feature<OpenSheets>
{
    [ReducerMethod]
    public static OpenSheets On(OpenSheets state, ISheetWanted wanted) => state.WithOnTop(wanted.Sheet);

    [ReducerMethod]
    public static OpenSheets On(OpenSheets state, ISheetDone done) => state.Without(done.Sheet);

    public override string GetName() => nameof(OpenSheets);

    protected override OpenSheets GetInitialState() => OpenSheets.None;
}
