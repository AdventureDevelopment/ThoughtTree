using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Outline;

public sealed record ItemMenuEntryLook(BarIconShape Icon, FeatureText Text, LinkTarget? Link, string TestId)
{
    public static ItemMenuEntryLook Of(ItemMenuEntry entry, OfferedLooks offered) => entry.Accept(new Looks(offered));

    private sealed class Looks : IItemMenuEntryVisitor<ItemMenuEntryLook>
    {
        private readonly OfferedLooks offered;

        public Looks(OfferedLooks offered) => this.offered = offered;

        public ItemMenuEntryLook VisitFocus() => new(BarIconShape.Focus, FeatureText.Of<OutlineTexts>(OutlineTexts.Focus), null, TestIds.OpenFocus);

        public ItemMenuEntryLook VisitOpenLink(LinkTarget target) => new(BarIconShape.OpenLink, FeatureText.Of<OutlineTexts>(OutlineTexts.OpenLink), target, TestIds.OpenLink);

        public ItemMenuEntryLook VisitOffered(IUserCommand command) => this.offered.Of(command.Name);

        public ItemMenuEntryLook VisitImport() => new(BarIconShape.Import, FeatureText.Of<OutlineTexts>(OutlineTexts.Import), null, TestIds.OpenImport);
    }
}
