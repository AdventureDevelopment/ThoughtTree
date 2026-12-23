using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeStepMarks : IStepMarks
{
    public Task SetAsync(StepName name) => Task.CompletedTask;

    public Task SetAsync(StepName name, ItemCount items) => Task.CompletedTask;
}
