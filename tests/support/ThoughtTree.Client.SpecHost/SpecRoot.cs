using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecRoot : ComponentBase, IDisposable
{
    private int starts;
    private int? shownStart = 0;

    [Inject]
    private SpecRun Run { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    public static void TakeThePlaceOfRoot(RootComponentMappingCollection components)
    {
        var root = components.Single(component => component.ComponentType == typeof(Root));
        components[components.IndexOf(root)] = new RootComponentMapping(typeof(SpecRoot), root.Selector);
    }

    public void Dispose()
    {
        this.Run.Stopping -= this.Stop;
        this.Run.Started -= this.Start;
    }

    protected override void OnInitialized()
    {
        this.Run.Stopping += this.Stop;
        this.Run.Started += this.Start;
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (this.shownStart is { } start)
        {
            builder.OpenComponent<Root>(0);
            builder.SetKey(start);
            builder.CloseComponent();
        }
    }

    private void Stop()
    {
        this.shownStart = null;
        this.StateHasChanged();
        this.Navigation.NavigateTo(this.Navigation.BaseUri);
    }

    private void Start()
    {
        this.shownStart = ++this.starts;
        this.StateHasChanged();
    }
}
