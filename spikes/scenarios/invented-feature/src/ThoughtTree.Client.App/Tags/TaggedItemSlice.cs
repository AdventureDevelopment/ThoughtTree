using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Tags;

internal sealed class TaggedItemSlice : Feature<TaggedItem>
{
    [ReducerMethod]
    public static TaggedItem On(TaggedItem state, TagsOpened opened) => state with { Item = opened.Item };

    [ReducerMethod]
    public static TaggedItem On(TaggedItem state, ISheetDone done) => done.Sheet == TagsParts.Sheet ? TaggedItem.None : state;

    public override string GetName() => nameof(TaggedItem);

    protected override TaggedItem GetInitialState() => TaggedItem.None;
}
