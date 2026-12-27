using Contributions.App.General;
using Contributions.App.Harness;
using Microsoft.JSInterop;

namespace Contributions.Shell.Harness;

/// Called by the scripts in harness/.
public sealed class Measurement(AppHarness app)
{
    private readonly AppHarness app = app;

    [JSInvokable]
    public Timing[] Run(int runs, int eventsPerRun) => this.app.Run(runs, eventsPerRun);

    [JSInvokable]
    public double MegabytesInUse() => this.app.MegabytesInUse();

    [JSInvokable]
    public void ArchiveAllButOne() => this.app.ArchiveAllButOne();

    [JSInvokable]
    public void JumpTo(string pane, string item) => this.app.JumpTo(pane, item);

    [JSInvokable]
    public void MoveElsewhere(string item, string parent) => this.app.MoveElsewhere(item, parent);

    [JSInvokable]
    public void SheetArrives() => this.app.SheetArrives();

    [JSInvokable]
    public void ArchiveElsewhere(string item) => this.app.ArchiveElsewhere(item);
}

public sealed class HarnessEntry : IEntry
{
    public string Name => "harness";

    public void Register(Registry registry) => registry.Brings<AppHarness>().Fills(PlaceNames.PageTop, typeof(HarnessPart)).Fills(PlaceNames.Over("arrived"), typeof(ArrivedSheet));
}
