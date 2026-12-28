using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed record ItemMenuEntryLook(BarIconShape Icon, string TextKey, LinkTarget? Link, string TestId)
{
    public static ItemMenuEntryLook Of(ItemMenuEntry entry, OfferedLooks offered) => entry.Accept(new Looks(offered));

    private sealed class Looks : IItemMenuEntryVisitor<ItemMenuEntryLook>
    {
        private readonly OfferedLooks offered;

        public Looks(OfferedLooks offered) => this.offered = offered;

        public ItemMenuEntryLook VisitFocus() => new(BarIconShape.Focus, OutlineTexts.Focus, null, TestIds.OpenFocus);

        public ItemMenuEntryLook VisitOpenLink(LinkTarget target) => new(BarIconShape.OpenLink, OutlineTexts.OpenLink, target, TestIds.OpenLink);

        public ItemMenuEntryLook VisitOffered(IUserCommand command) => this.offered.Of(command.Name);

        public ItemMenuEntryLook VisitImport() => new(BarIconShape.Import, OutlineTexts.Import, null, TestIds.OpenImport);
    }
}
