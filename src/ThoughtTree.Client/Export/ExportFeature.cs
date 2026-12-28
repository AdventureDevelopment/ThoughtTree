using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Export;

public sealed class ExportFeature : IAppPart, IHaveTestIds
{
    private const string ArrowOutOfABox = "M12 15V4M8 8l4-4 4 4M5 13v6h14v-6";

    private static readonly ItemMenuEntryLook MenuEntry = new(BarIconShape.Of(ArrowOutOfABox), FeatureText.Of<ExportTexts>(ExportTexts.MenuEntry), null, ExportTestIds.MenuEntry);

    public IReadOnlyList<string> TestIds => ExportTestIds.All;

    public void Register(PartsRegistry parts)
    {
        new ExportParts().Register(parts);
        parts
            .Fills(PlaceName.InTheSheet(ExportParts.Sheet), typeof(ExportSheetView))
            .Brings(new OfferedLook(ExportParts.Open, MenuEntry))
            .Brings(MessageWording.For<ExportMessage>(TextOf))
            .Brings(MessageWording.For<NotSavedMessage>(_ => FeatureText.Of<ExportTexts>(ExportTexts.NotSaved)));
    }

    private static FeatureText TextOf(ExportMessage message) =>
        FeatureText.Of<ExportTexts>(ExportTexts.ExportedKeyOf(message.Exported), message.Exported.Value, message.File.Text);
}
