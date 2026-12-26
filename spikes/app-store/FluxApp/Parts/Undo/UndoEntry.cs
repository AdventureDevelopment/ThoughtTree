using AppStore.Flux.General;
using AppStore.Flux.Parts.Undo;

namespace AppStore.FluxShell.Parts.Undo;

public sealed class UndoEntry : IEntry
{
    public string Name => "undo";

    public void Register(Registry registry) => registry.Hears(typeof(UndoFeature), typeof(UndoReducers), typeof(UndoEffects));
}
