using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Core;

public sealed partial class FilledPlace : ComponentBase
{
    [Parameter]
    [EditorRequired]
    public PlaceName Name { get; set; }

    [CascadingParameter]
    private Fillings Fillings { get; set; } = default!;

    private IEnumerable<Type> Components => this.Fillings.Of(this.Name);
}
