using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Export;

public sealed class ExportFeature : IAppPart
{
    public void Register(PartsRegistry parts)
    {
        new ExportParts().Register(parts);
        parts
            .Fills(PlaceName.InTheSheet(ExportParts.Sheet), typeof(ExportSheetView))
            .Brings(new OfferedLook(ExportParts.Open, new(BarIconShape.Export, OutlineTexts.Export, null, TestIds.OpenExport)))
            .Brings(MessageWording.For<ExportMessage>(message => FeatureText.Of<ExportTexts>(ExportTexts.ExportedKeyOf(message.Exported), message.Exported.Value, message.File.Text)))
            .Brings(MessageWording.For<NotSavedMessage>(_ => FeatureText.Of<ExportTexts>(ExportTexts.NotSaved)));
    }
}
