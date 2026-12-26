using LineSpike.App.C.Capture;
using LineSpike.App.C.Focus;
using LineSpike.App.C.Outline;
using LineSpike.App.C.Writing;
using LineSpike.App.General;

namespace LineSpike.App.C;

public static class Entries
{
    public static void Register(Registry registry) => registry
        .Brings<LineWriting>()
        .Hears(typeof(OutlineFeature), typeof(OutlineReducers), typeof(OutlineEffects)).Brings<OutlineDisplay>()
        .Brings<OutlineKept>().As<IKept, OutlineKept>().As<IWriter, OutlineKept>()
        .Hears(typeof(CaptureFeature), typeof(CaptureReducers), typeof(CaptureEffects)).Brings<CaptureDisplay>()
        .Brings<CaptureKept>().As<IKept, CaptureKept>().As<IWriter, CaptureKept>()
        .Hears(typeof(FocusFeature), typeof(FocusReducers), typeof(FocusEffects)).Brings<FocusDisplay>().As<IHome, FocusDisplay>()
        .Brings<FocusKept>().As<IKept, FocusKept>().As<IWriter, FocusKept>();
}
