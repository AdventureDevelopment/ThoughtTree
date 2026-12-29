using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Tags;

internal sealed record OpenTags(ItemId Item) : IUserCommand
{
    public CommandName Name => TagsParts.Open;
}
