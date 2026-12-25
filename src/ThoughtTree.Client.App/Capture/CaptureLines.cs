using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Capture;

internal static class CaptureLines
{
    public static LogLine Open { get; } = LogLine.Of("capture.open");

    public static LogLine Close { get; } = LogLine.Of("capture.close");
}
