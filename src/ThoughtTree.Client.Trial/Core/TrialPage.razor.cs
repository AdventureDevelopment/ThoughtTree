using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Core;

public sealed partial class TrialPage : FluxorComponent
{
    [Inject]
    private Fillings Fillings { get; set; } = default!;
}
