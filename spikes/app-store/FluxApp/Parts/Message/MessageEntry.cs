using AppStore.Flux.General;
using AppStore.Flux.Parts.Message;

namespace AppStore.FluxShell.Parts.Message;

public sealed class MessageEntry : IEntry
{
    public string Name => "message";

    public void Register(Registry registry) => registry
        .Hears(typeof(MessageFeature), typeof(MessageReducers))
        .Says(MessageDisplay.Archived)
        .Fills(PlaceNames.PageStatus, typeof(MessagePart));
}
