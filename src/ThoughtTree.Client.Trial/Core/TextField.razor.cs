using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;

namespace ThoughtTree.Client.Trial.Core;

public sealed partial class TextField : ComponentBase
{
    private const string Escape = nameof(Escape);

    [Parameter]
    [EditorRequired]
    public string Id { get; set; } = "";

    [Parameter]
    [EditorRequired]
    public string Text { get; set; } = "";

    [Parameter]
    public EventCallback<string> Typed { get; set; }

    [Parameter]
    public EventCallback Cancelled { get; set; }

    [Parameter]
    public EventCallback Left { get; set; }

    [Inject]
    private IStringLocalizer<LineTexts> Texts { get; set; } = default!;

    private Task TypeAsync(string text) => this.Typed.InvokeAsync(text);

    private Task KeyDownAsync(KeyboardEventArgs pressed) =>
        pressed is { Key: Escape, IsComposing: false } ? this.Cancelled.InvokeAsync() : Task.CompletedTask;
}
