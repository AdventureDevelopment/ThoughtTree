using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.General;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PlantedLook : IAppPart
{
    private readonly string testId;

    public PlantedLook(string testId) => this.testId = testId;

    public void Register(PartsRegistry parts) =>
        parts.Brings(new OfferedLook(PlantedSheet.Open, new(BarIconShape.Empty, FeatureText.Of<OutlineTexts>(OutlineTexts.Done), null, this.testId)));
}
