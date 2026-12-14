using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed partial class DragGestures : IDragGestures
{
    private const string Import = "import";

    private const string ModulePath = "./js/drag-gestures.js";

    private const string Attach = "attach";

    private readonly IJSRuntime javaScript;
    private readonly ILogger<DragGestures> log;
    private IJSObjectReference? module;
    private string? attachedOutline;
    private DotNetObjectReference<DragLifting>? lifting;

    public DragGestures(IJSRuntime javaScript, ILogger<DragGestures> log)
    {
        this.javaScript = javaScript;
        this.log = log;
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
        try
        {
            this.module ??= await this.javaScript.InvokeAsync<IJSObjectReference>(Import, ModulePath);
            await this.module.InvokeVoidAsync(Attach, outline, this.lifting);
        }
        catch (JSException failure)
        {
            this.attachedOutline = null;
            this.LogFailedAttach(failure.Message);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Attaching the drag gestures failed: {Reason}")]
    private partial void LogFailedAttach(string reason);
}
