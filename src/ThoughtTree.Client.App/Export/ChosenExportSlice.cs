using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class ChosenExportSlice : Feature<ChosenExport>
{
    [ReducerMethod]
    public static ChosenExport On(ChosenExport state, ExportOpened opened) => state with { Choice = opened.Choice };

    [ReducerMethod]
    public static ChosenExport On(ChosenExport state, FormatChosen chosen) => state with { Choice = state.Choice?.With(chosen.Format) };

    [ReducerMethod(typeof(WarningConfirmed))]
    public static ChosenExport OnConfirmed(ChosenExport state) => state with { Choice = state.Choice?.Tick() };

    [ReducerMethod(typeof(WarningExplained))]
    public static ChosenExport OnExplained(ChosenExport state) => state with { Choice = state.Choice?.Explain() };

    [ReducerMethod]
    public static ChosenExport On(ChosenExport state, ISheetDone done) => done.Sheet == ExportParts.Sheet ? ChosenExport.None : state;

    public override string GetName() => nameof(ChosenExport);

    protected override ChosenExport GetInitialState() => ChosenExport.None;
}
