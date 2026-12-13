using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Specs.Support;

public sealed class RecordingDragGestures : IDragGestures
{
    public int Attachments { get; private set; }

    public Task AttachAsync(ElementReference outline)
    {
        this.Attachments++;
        return Task.CompletedTask;
    }
}
