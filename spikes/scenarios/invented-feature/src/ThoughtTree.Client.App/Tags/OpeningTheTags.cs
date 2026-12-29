using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Tags;

internal sealed class OpeningTheTags : Listener<OpenTags>
{
    public OpeningTheTags(ListenerErrors errors)
        : base(errors)
    {
    }

    protected override void Hear(OpenTags heard, IDispatcher appStore) => appStore.Dispatch(new TagsOpened(heard.Item));
}
