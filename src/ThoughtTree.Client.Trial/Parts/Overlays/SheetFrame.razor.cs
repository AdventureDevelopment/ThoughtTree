using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Parts.Overlays;

namespace ThoughtTree.Client.Trial.Parts.Overlays;

public sealed partial class SheetFrame : FluxorComponent
{
    private const string Escape = nameof(Escape);

    [Inject]
    private OverlaysDisplay Display { get; set; } = default!;

    [Inject]
    private IDispatcher Dispatcher { get; set; } = default!;

    [Inject]
    private IKeyboardFocus KeyboardFocus { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SheetTexts> Texts { get; set; } = default!;

    private SheetShown Sheet => this.Display.Shown;

    private bool IsOpen => this.Sheet.IsOpen();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.IsOpen && !await this.KeyboardFocus.IsIn(this.Sheet.Element).ConfigureAwait(true))
        {
            await this.KeyboardFocus.MoveTo(this.Sheet.Element).ConfigureAwait(true);
        }
    }

    private void Close() => this.Dispatcher.Dispatch(this.Sheet.WhenClosed());

    private void KeyDown(KeyboardEventArgs pressed)
    {
        if (pressed.Key == Escape)
        {
            this.Close();
        }
    }
}
