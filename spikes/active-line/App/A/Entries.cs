using Fluxor;
using LineSpike.App.A.Capture;
using LineSpike.App.A.Focus;
using LineSpike.App.A.Lines;
using LineSpike.App.A.Outline;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A;

public static class Entries
{
    public static void Register(Registry registry) => registry
        .Hears(typeof(LinesFeature), typeof(LinesReducers), typeof(LinesEffects)).Brings<LinesKept>().As<IKept, LinesKept>().As<IWriter, LinesKept>()
        .Hears(typeof(OutlineEffects)).Brings<OutlineDisplay>()
        .Hears(typeof(CaptureFeature), typeof(CaptureReducers), typeof(CaptureEffects)).Brings<CaptureDisplay>()
        .Hears(typeof(FocusFeature), typeof(FocusReducers), typeof(FocusEffects)).Brings<FocusDisplay>().As<IHome, FocusDisplay>()
        .Brings<LineInOutline>().As<IOutlineGap, LineInOutline>()
        .Brings<LineInCapture>().As<ICaptureGap, LineInCapture>()
        .Brings<LineInHeading>().As<IHeadingField, LineInHeading>()
        .Brings<OutlineOwnsLines>().As<ILineOwner, OutlineOwnsLines>()
        .Brings<CaptureOwnsLines>().As<ILineOwner, CaptureOwnsLines>()
        .Brings<FocusOwnsLines>().As<ILineOwner, FocusOwnsLines>();
}
