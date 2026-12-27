using LineSpike.App.B.Capture;
using LineSpike.App.B.Focus;
using LineSpike.App.B.Lines;
using LineSpike.App.B.Outline;
using LineSpike.App.General;

namespace LineSpike.App.B;

public static class Entries
{
    public static void Register(Registry registry) => registry
        .Hears(typeof(LinesFeature), typeof(LinesReducers), typeof(LinesEffects)).Brings<LinesKept>().As<IKept, LinesKept>().As<IWriter, LinesKept>()
        .Hears(typeof(OutlineEffects)).Brings<OutlineDisplay>()
        .Hears(typeof(CaptureFeature), typeof(CaptureReducers), typeof(CaptureEffects)).Brings<CaptureDisplay>()
        .Hears(typeof(FocusFeature), typeof(FocusReducers), typeof(FocusEffects)).Brings<FocusDisplay>().As<IHome, FocusDisplay>();
}
