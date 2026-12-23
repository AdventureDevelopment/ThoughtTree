using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class StepMarks : IStepMarks
{
    private const string ModulePath = "./js/step-marks.js";

    private const string Set = "set";

    private readonly JavaScriptModule module;

    public StepMarks(IJSRuntime javaScript, ILogger<StepMarks> log)
    {
        this.module = new JavaScriptModule(javaScript, ModulePath, log);
    }

    public Task SetAsync(StepName name) => this.module.CallAsync(Set, name.Text);

    public Task SetAsync(StepName name, ItemCount items) => this.module.CallAsync(Set, name.Text, new { items = items.Value });
}
