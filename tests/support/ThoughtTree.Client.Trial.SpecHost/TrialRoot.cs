using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using ThoughtTree.Client.Trial.Core;

namespace ThoughtTree.Client.Trial.SpecHost;

public sealed class TrialRoot : ComponentBase
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.OpenComponent<TrialPage>(0);
        builder.CloseComponent();
    }
}
