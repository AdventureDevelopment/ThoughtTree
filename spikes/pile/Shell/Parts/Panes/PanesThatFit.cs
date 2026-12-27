using Contributions.App.General;

namespace Contributions.Shell.Parts.Panes;

/// Decided once, when the app opens: on a phone only the left one is drawn.
public sealed record PanesThatFit(IReadOnlyList<PaneId> All);
