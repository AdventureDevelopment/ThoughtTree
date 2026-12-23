using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public interface IStepMarks
{
    public Task SetAsync(StepName name);

    public Task SetAsync(StepName name, ItemCount items);
}
