using Fluxor.Blazor.Web.Components;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public abstract class SmartComponent : FluxorComponent
{
    protected override void OnInitialized()
    {
        base.OnInitialized();
        this.SubscribeToAction<IAppEvent>(this.DrawAgain);
    }

    private void DrawAgain(IAppEvent happened) => this.StateHasChanged();
}
