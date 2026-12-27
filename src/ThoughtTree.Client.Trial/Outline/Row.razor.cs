using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.Trial.App.Outline;

namespace ThoughtTree.Client.Trial.Outline;

public sealed partial class Row : ComponentBase
{
    private const string Enter = nameof(Enter);

    [Parameter]
    [EditorRequired]
    public RowShown Shown { get; set; } = default!;

    [Parameter]
    public EventCallback<RowShown> Tapped { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private bool IsWriting => this.Shown.IsWriting();

    private bool HasRows => this.Shown.HasRows();

    private int Level => this.Shown.Level.Number;

    private string Selected => this.Shown.IsSelected() ? "true" : "false";

    private string RowClass => this.Shown.IsSelected() ? "row selected" : "row";

    private string RowsClass => this.Shown.Level.IsOdd() ? "children at-even-level" : "children at-odd-level";

    private string TitleClass => this.Shown.Title.IsMissing() ? "row-title untitled" : "row-title";

    private string Title => this.Shown.Title.IsMissing() ? this.Texts[OutlineTexts.Untitled].Value : this.Shown.Title.Text;

    private Task TapAsync() => this.Tapped.InvokeAsync(this.Shown);

    private Task KeyPressAsync(KeyboardEventArgs pressed) => pressed.Key == Enter ? this.TapAsync() : Task.CompletedTask;
}
