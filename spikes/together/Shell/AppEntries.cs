using Contributions.App.Features.Archive;
using Contributions.App.Features.Move;
using Contributions.App.Features.Note;
using Contributions.App.Features.SavedViews;
using Contributions.App.Features.Star;
using Contributions.App.Features.Tags;
using Contributions.App.Features.Templates;
using Contributions.App.General;
using Contributions.App.Parts.Decorations;
using Contributions.App.Parts.Targets;
using Contributions.Shell.Features.Capture;
using Contributions.Shell.Features.Export;
using Contributions.Shell.Features.Focus;
using Contributions.Shell.Features.Map;
using Contributions.Shell.Features.MultiSelect;
using Contributions.Shell.Features.Outline;
using Contributions.Shell.Features.Search;
using Contributions.Shell.Parts.Bar;
using Contributions.Shell.Parts.History;
using Contributions.Shell.Parts.Menu;
using Contributions.Shell.Parts.Overlays;
using Contributions.Shell.Parts.Panes;

namespace Contributions.Shell;

/// All features and parts of the app. The order is the order in the menus, of the views and of the decorations at a spot.
public static class AppEntries
{
    public static readonly IReadOnlyList<IEntry> Parts =
    [
        new HistoryEntry(),
        new PanesEntry(),
        new OverlaysEntry(),
        new MenuEntry(),
        new BarEntry(),
        new TargetsEntry(),
        new DecorationsEntry(),
    ];

    public static readonly IReadOnlyList<IEntry> Features =
    [
        new OutlineEntry(),
        new MultiSelectEntry(),
        new SavedViewsEntry(),
        new FocusEntry(),
        new SearchEntry(),
        new MoveEntry(),
        new ArchiveEntry(),
        new TagsEntry(),
        new StarEntry(),
        new ExportEntry(),
        new CaptureEntry(),
        new NoteEntry(),
        new TemplatesEntry(),
        new MapEntry(),
    ];
}
