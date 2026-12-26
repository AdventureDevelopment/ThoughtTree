using AppStore.Shared.Events;
using AppStore.Shared.Parts.Sheets;
using Fluxor;

namespace AppStore.Flux.Parts.Sheets;

public sealed class ScreenFeature : Feature<ScreenState>
{
    public override string GetName() => "screen";

    protected override ScreenState GetInitialState() => ScreenState.Start;
}

public static class ScreenReducers
{
    [ReducerMethod]
    public static ScreenState On(ScreenState state, SheetReady ready) => new(state.Sheets.Add(ready.Sheet));

    [ReducerMethod]
    public static ScreenState On(ScreenState state, SheetClosed closed) => new(state.Sheets.Remove(closed.Sheet));
}
