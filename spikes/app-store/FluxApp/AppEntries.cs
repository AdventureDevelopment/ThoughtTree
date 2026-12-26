using AppStore.Flux.General;
using AppStore.FluxShell.Features.Archive;
using AppStore.FluxShell.Features.Capture;
using AppStore.FluxShell.Features.Import;
using AppStore.FluxShell.Features.Outline;
using AppStore.FluxShell.Parts.Bar;
using AppStore.FluxShell.Parts.Interaction;
using AppStore.FluxShell.Parts.Message;
using AppStore.FluxShell.Parts.Persist;
using AppStore.FluxShell.Parts.Undo;

namespace AppStore.FluxShell;

/// All features and parts of the app. The order is the order in the menus.
public static class AppEntries
{
    public static readonly IReadOnlyList<IEntry> Features = [new OutlineEntry(), new ArchiveEntry(), new CaptureEntry(), new ImportEntry()];

    public static readonly IReadOnlyList<IEntry> Parts = [new InteractionEntry(), new MessageEntry(), new UndoEntry(), new BarEntry(), new PersistEntry()];
}
