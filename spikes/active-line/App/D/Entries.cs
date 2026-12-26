using LineSpike.App.D.Capture;
using LineSpike.App.D.Focus;
using LineSpike.App.D.Lines;
using LineSpike.App.D.Outline;
using LineSpike.App.General;

namespace LineSpike.App.D;

public static class Entries
{
    public static void Register(Registry registry) => registry
        .Hears(typeof(LinesFeature), typeof(LinesReducers), typeof(LinesEffects)).Brings<LinesKept>().As<IKept, LinesKept>().As<IWriter, LinesKept>()
        .Hears(typeof(OutlineEffects)).Brings<OutlineDisplay>()
        .Hears(typeof(CaptureFeature), typeof(CaptureReducers), typeof(CaptureEffects)).Brings<CaptureDisplay>()
        .Hears(typeof(FocusFeature), typeof(FocusReducers), typeof(FocusEffects)).Brings<FocusDisplay>().As<IHome, FocusDisplay>();
}
