using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Adapters;

public sealed class BrowserKeyboardFocus(PageScript script) : IKeyboardFocus
{
    private readonly PageScript script = script;

    public Task MoveTo(ElementId element) => this.script.Tell("moveKeyboardTo", element.Value);

    public Task<bool> IsIn(ElementId element) => this.script.Ask<bool>("isKeyboardIn", element.Value);
}
