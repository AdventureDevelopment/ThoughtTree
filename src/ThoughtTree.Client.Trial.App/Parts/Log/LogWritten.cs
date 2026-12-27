using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Log;

public sealed record LogWritten(LogLine Line) : AppEvent;
