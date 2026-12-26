using AppStore.Flux.General;
using AppStore.Flux.Parts.Interaction;

namespace AppStore.FluxShell.Parts.Interaction;

public sealed class InteractionEntry : IEntry
{
    public string Name => "interaction";

    public void Register(Registry registry) => registry
        .Hears(typeof(InteractionFeature), typeof(PanesReducers), typeof(WritingReducers), typeof(SheetsReducers), typeof(FittingReducers), typeof(WritingEffects))
        .Fills(PlaceNames.RowStart, typeof(TickInRow))
        .Fills(PlaceNames.Title, typeof(TitleField))
        .Fills(PlaceNames.PageSheet, typeof(OpenSheet));
}
