using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.Outline;
using ThoughtTree.Client.Trial.Parts.Logging;
using ThoughtTree.Client.Trial.Parts.Overlays;

namespace ThoughtTree.Client.Trial;

public static class Features
{
    public static IReadOnlyList<IFeature> All { get; } =
    [
        new OutlineFeature(),
        new OverlaysPart(),
        new LogPart(),
    ];
}
