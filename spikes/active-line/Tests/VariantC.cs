using Fluxor;
using LineSpike.App.C;
using LineSpike.App.C.Capture;
using LineSpike.App.C.Focus;
using LineSpike.App.C.Outline;
using LineSpike.App.General;
using LineSpike.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace LineSpike.Tests;

public sealed class VariantC(IServiceProvider services) : IVariant
{
    public IReadOnlyList<Row> Outline => services.GetRequiredService<OutlineDisplay>().Rows;

    public IReadOnlyList<Row>? Capture => services.GetRequiredService<CaptureDisplay>().Rows;

    public string? Heading => services.GetRequiredService<FocusDisplay>().Heading;

    public Line? InOutline => services.GetRequiredService<IState<OutlineState>>().Value.Line?.Line;

    public Line? InCapture => services.GetRequiredService<IState<CaptureState>>().Value.Line?.Line;

    public Line? InHeading => services.GetRequiredService<IState<FocusState>>().Value.Line?.Line;

    public object Rename(ItemId item) => new RenameHere(item);

    public object NewLineBelow(ItemId item) => new NewLineBelow(item);

    public object Focus(ItemId item) => new FocusOpened(item);

    public object RenameHeading() => new RenameHeading();

    public object OpenCapture() => new OpenCapture();
}

public sealed class ScenariosOfC() : Scenarios(Entries.Register, services => new VariantC(services));
