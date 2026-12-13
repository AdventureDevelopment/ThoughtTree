using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client;

public interface IDragGestures
{
    public Task AttachAsync(ElementReference outline);
}
