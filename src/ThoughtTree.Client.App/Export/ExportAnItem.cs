using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class ExportAnItem : IItemCommand
{
    public CommandName Name => ExportParts.Open;

    public ItemsHandled Handles => ItemsHandled.One;

    public bool IsAvailableFor(ItemsInQuestion items) => true;

    public IUserCommand CommandFor(ItemsInQuestion items) => new OpenExport(items.Items.Single());
}
