using Contributions.App.Features.Capture;
using Contributions.App.General;

namespace Contributions.Shell.Features.Capture;

public sealed class CaptureEntry : IEntry
{
    public string Name => "capture";

    public void Register(Registry registry) => registry
        .Hears(typeof(CaptureFeature), typeof(CaptureReducers), typeof(CaptureEffects))
        .Brings<CaptureDisplay>()
        .Brings<IOpenThings, CaptureDisplay>()
        .Fills(PlaceNames.PageTop, typeof(CaptureButton))
        .Fills(PlaceNames.PageOver, typeof(CaptureSheet));
}
