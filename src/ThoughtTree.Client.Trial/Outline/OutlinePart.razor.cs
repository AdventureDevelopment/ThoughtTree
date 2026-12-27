using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Trial.App.Outline;

namespace ThoughtTree.Client.Trial.Outline;

public sealed partial class OutlinePart : FluxorComponent
{
    [Inject]
    private OutlineDisplay Display { get; set; } = default!;

    [Inject]
    private IDispatcher Dispatcher { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private OutlineShown Outline => this.Display.Shown;

    private void Tap(RowShown row) => this.Dispatcher.Dispatch(row.WhenTapped);
}
