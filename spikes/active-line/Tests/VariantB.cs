using Fluxor;
using LineSpike.App.B;
using LineSpike.App.B.Capture;
using LineSpike.App.B.Focus;
using LineSpike.App.B.Lines;
using LineSpike.App.B.Outline;
using LineSpike.App.General;
using LineSpike.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace LineSpike.Tests;

public sealed class VariantB(IServiceProvider services) : IVariant
{
    public IReadOnlyList<Row> Outline => services.GetRequiredService<OutlineDisplay>().Rows;

    public IReadOnlyList<Row>? Capture => services.GetRequiredService<CaptureDisplay>().Rows;

    public string? Heading => services.GetRequiredService<FocusDisplay>().Heading;

    public Line? InOutline => this.Lines.Of(OutlineDisplay.Opener);

    public Line? InCapture => this.Lines.Of(CaptureDisplay.Opener);

    public Line? InHeading => this.Lines.Of(FocusDisplay.Opener);

    private LinesState Lines => services.GetRequiredService<IState<LinesState>>().Value;

    public object Rename(ItemId item) => new RenameHere(item);

    public object NewLineBelow(ItemId item) => new NewLineBelow(item);

    public object Focus(ItemId item) => new FocusOpened(item);

    public object RenameHeading() => new RenameHeading();

    public object OpenCapture() => new OpenCapture();
}

public sealed class ScenariosOfB() : Scenarios(Entries.Register, services => new VariantB(services));
