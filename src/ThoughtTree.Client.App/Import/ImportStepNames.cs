using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Import;

public static class ImportStepNames
{
    public static StepName Reading { get; } = new("import.reading");

    public static StepName Sheet { get; } = new("import.sheet");

    public static StepName Refused { get; } = new("import.refused");

    public static StepName Adding { get; } = new("import.adding");

    public static StepName Drawing { get; } = new("import.drawing");

    public static StepName Shown { get; } = new("import.shown");

    public static StepName Cancelled { get; } = new("import.cancelled");
}
