using Contributions.App.Features.Archive;
using Contributions.App.Features.Star;
using Contributions.App.Features.Tags;
using Contributions.App.General;
using Contributions.App.Parts.Decorations;
using Contributions.Shell.Features.Focus;
using Contributions.Shell.Features.Outline;
using Contributions.Shell.Features.Search;
using Contributions.Shell.Parts.Bar;
using Contributions.Shell.Parts.Interaction;

namespace Contributions.Shell;

/// All features and parts of the app. The order is the order in the menus, of the views and of the decorations at a spot.
public static class AppEntries
{
    public static readonly IReadOnlyList<IEntry> Parts = [new BarEntry(), new InteractionEntry(), new DecorationsEntry()];

    public static readonly IReadOnlyList<IEntry> Features =
    [
        new OutlineEntry(),
        new FocusEntry(),
        new SearchEntry(),
        new ArchiveEntry(),
        new TagsEntry(),
        new StarEntry(),
    ];
}
