using AppStore.Flux.Features.Archive;
using AppStore.Flux.General;

namespace AppStore.FluxShell.Features.Archive;

public sealed class ArchiveEntry : IEntry
{
    public string Name => "archive";

    public void Register(Registry registry) => registry.Offers<ArchiveOffer>();
}
