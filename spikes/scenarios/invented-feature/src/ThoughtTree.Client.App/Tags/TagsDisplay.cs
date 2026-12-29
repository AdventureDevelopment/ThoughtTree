using Fluxor;

namespace ThoughtTree.Client.App.Tags;

public sealed class TagsDisplay
{
    private readonly IState<TaggedItem> state;

    internal TagsDisplay(IState<TaggedItem> state) => this.state = state;

    public bool IsOpen() => this.state.Value.Item is not null;
}
