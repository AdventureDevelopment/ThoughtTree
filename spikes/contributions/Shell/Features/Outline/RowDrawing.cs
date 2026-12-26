namespace Contributions.Shell.Features.Outline;

public enum RowDrawingKind
{
    EveryRow,
    NearTheScreen,
}

/// For the measurement: which rows are drawn.
public sealed record RowDrawing(RowDrawingKind Kind);
