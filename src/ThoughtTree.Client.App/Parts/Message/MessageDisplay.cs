using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Message;

public sealed class MessageDisplay
{
    private readonly IState<ShownMessage> state;

    internal MessageDisplay(IState<ShownMessage> state) => this.state = state;

    public ScreenMessage? Message => this.state.Value.Message;
}
