using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Testing.General;

public sealed class PlantedNeighbour : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Brings(new Fence());

    internal sealed class Fence;

    public sealed class NeedingIt : IAppPart
    {
        public void Register(PartsRegistry parts) => parts.Services.AddSingleton(services => new Gate(services.GetRequiredService<Fence>()));

        private sealed record Gate(Fence Fence);
    }
}
