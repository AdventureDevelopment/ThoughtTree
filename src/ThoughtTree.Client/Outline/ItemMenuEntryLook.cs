using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed record ItemMenuEntryLook(BarIconShape Icon, string TextKey, LinkTarget? Link)
{
    public static ItemMenuEntryLook Of(ItemMenuEntry entry) => entry.Accept(new Looks());

    private sealed class Looks : IItemMenuEntryVisitor<ItemMenuEntryLook>
    {
        public ItemMenuEntryLook VisitFocus() => new(BarIconShape.Focus, OutlineTexts.Focus, null);

        public ItemMenuEntryLook VisitOpenLink(LinkTarget target) => new(BarIconShape.OpenLink, OutlineTexts.OpenLink, target);

        public ItemMenuEntryLook VisitExport() => new(BarIconShape.Export, OutlineTexts.Export, null);

        public ItemMenuEntryLook VisitImport() => new(BarIconShape.Import, OutlineTexts.Import, null);
    }
}
