using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Tags;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Tags;

public sealed class TagsFeature : IAppPart, IHaveTestIds
{
    private const string Label = "M4 4h8l8 8-8 8-8-8z";

    private static readonly OfferedLook MenuEntry = new(TagsParts.Open, BarIconShape.Of(Label), FeatureText.Of<TagsTexts>(TagsTexts.MenuEntry), TagsTestIds.MenuEntry);

    public IReadOnlyList<string> TestIds => TagsTestIds.All;

    public void Register(PartsRegistry parts)
    {
        new TagsParts().Register(parts);
        parts.Fills(PlaceName.InTheSheet(TagsParts.Sheet), typeof(TagsSheetView)).Brings(MenuEntry);
    }
}
