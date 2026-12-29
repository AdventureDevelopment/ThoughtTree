using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public interface IDragGestures
{
    public Task AttachAsync(ElementReference outline, Func<NodeKey, LiftOutcome> lift);
}
