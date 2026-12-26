using AppStore.Flux.General;
using AppStore.Flux.Parts.Persist;
using Fluxor;

namespace AppStore.FluxShell.Parts.Persist;

public sealed class PersistEntry : IEntry
{
    public string Name => "persist";

    public void Register(Registry registry) => registry
        .Brings<IMiddleware, PersistMiddleware>()
        .Brings<IRemembers, PersistMiddleware>();
}
