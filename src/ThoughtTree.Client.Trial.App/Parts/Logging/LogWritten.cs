using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Logging;

public sealed record LogWritten(LogLine Line) : AppEvent;
