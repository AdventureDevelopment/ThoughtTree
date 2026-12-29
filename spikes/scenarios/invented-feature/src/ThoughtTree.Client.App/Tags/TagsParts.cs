using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Tags;

public sealed class TagsParts : IAppPart
{
    public static SheetName Sheet { get; } = SheetName.Of("tags");

    public static CommandName Open { get; } = CommandName.Of("item.tag");

    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(TaggedItemSlice), typeof(OpeningTheTags))
        .Offers(new TagAnItem())
        .Services
        .AddSingleton(services => new TagsDisplay(services.GetRequiredService<IState<TaggedItem>>()));
}
