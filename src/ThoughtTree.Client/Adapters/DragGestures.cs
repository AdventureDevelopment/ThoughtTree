using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class DragGestures : IDragGestures
{
    private const string ModulePath = "./js/drag-gestures.js";

    private const string Attach = "attach";

    private readonly JavaScriptModule module;
    private string? attachedOutline;
    private DotNetObjectReference<DragLifting>? lifting;

    public DragGestures(IJSRuntime javaScript, ILogger<DragGestures> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public async Task AttachAsync(ElementReference outline, Func<NodeKey, LiftOutcome> lift)
    {
        if (outline.Id == this.attachedOutline)
        {
            return;
        }

        this.attachedOutline = outline.Id;
        this.lifting?.Dispose();
        this.lifting = DotNetObjectReference.Create(new DragLifting(lift));
        if (!await this.module.TryCallAsync(Attach, outline, this.lifting))
        {
            this.attachedOutline = null;
        }
    }
}
