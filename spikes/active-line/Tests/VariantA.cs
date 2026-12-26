using Fluxor;
using LineSpike.App.A;
using LineSpike.App.A.Capture;
using LineSpike.App.A.Focus;
using LineSpike.App.A.Lines;
using LineSpike.App.A.Outline;
using LineSpike.App.General;
using LineSpike.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace LineSpike.Tests;

public sealed class VariantA(IServiceProvider services) : IVariant
{
    public IReadOnlyList<Row> Outline => services.GetRequiredService<OutlineDisplay>().Rows;

    public IReadOnlyList<Row>? Capture => services.GetRequiredService<CaptureDisplay>().Rows;

    public string? Heading => services.GetRequiredService<FocusDisplay>().Heading;

    public Line? InOutline => this.Lines.Of(OutlineOwnsLines.Owner);

    public Line? InCapture => this.Lines.Of(CaptureOwnsLines.Owner);

    public Line? InHeading => this.Lines.Of(FocusOwnsLines.Owner);

    private LinesState Lines => services.GetRequiredService<IState<LinesState>>().Value;

    public object Rename(ItemId item) => new RenameHere(item);

    public object NewLineBelow(ItemId item) => new NewLineBelow(item);

    public object Focus(ItemId item) => new FocusOpened(item);

    public object RenameHeading() => new RenameHeading();

    public object OpenCapture() => new OpenCapture();
}

public sealed class ScenariosOfA() : Scenarios(Entries.Register, services => new VariantA(services));
