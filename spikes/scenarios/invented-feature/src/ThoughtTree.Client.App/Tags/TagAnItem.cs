using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Tags;

internal sealed class TagAnItem : IItemCommand
{
    public CommandName Name => TagsParts.Open;

    public ItemsHandled Handles => ItemsHandled.One;

    public bool IsAvailableFor(ItemsInQuestion items) => true;

    public IUserCommand CommandFor(ItemsInQuestion items) => new OpenTags(items.Items.Single());
}
