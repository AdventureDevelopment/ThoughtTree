using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

/// <summary>The outline screen: the tree's lines, the bottom bar and, while a title is edited, the editing toolbar (D-52, D-54, D-91).</summary>
public sealed partial class OutlinePage
{
    private readonly Dictionary<RowKey, ElementReference> rowElements = [];
    private ElementReference titleInput;
    private RowKey? focusedRow;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    /// <summary>Moves the keyboard focus once to the row the screen names, after it was rendered (ADR-033, ADR-041).</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var target = this.Screen.FocusedRow;
        if (target == this.focusedRow)
        {
            return;
        }

        this.focusedRow = target;
        if (target is not { } row)
        {
            return;
        }

        var element = this.Screen.Mode switch
        {
            ScreenMode.Editing => this.titleInput,
            ScreenMode.Browsing => this.rowElements[row],
        };
        await element.FocusAsync();
    }

    private static string RowClass(RowState state) => state switch
    {
        RowState.Plain => "row",
        RowState.Selected => "row selected",
        RowState.Editing => "row editing",
    };

    private static string Selected(RowState state) => state switch
    {
        RowState.Plain => "false",
        RowState.Selected or RowState.Editing => "true",
    };

    private static string? Expanded(OutlineRow row) => row.Children.Count > 0 ? "true" : null;

    private static string TitleId(OutlineRow row) => $"title-{row.Key}";

    private int TabIndex(OutlineRow row) => row.Key == this.Screen.TabStop ? 0 : -1;

    private void OnRowKey(KeyboardEventArgs key)
    {
        switch (key.Key)
        {
            case "ArrowDown":
                this.Screen.SelectBelow();
                break;
            case "ArrowUp":
                this.Screen.SelectAbove();
                break;
            case "ArrowRight":
                this.Screen.SelectFirstChild();
                break;
            case "ArrowLeft":
                this.Screen.SelectParent();
                break;
            case "Home":
                this.Screen.SelectFirst();
                break;
            case "End":
                this.Screen.SelectLast();
                break;
            case "Enter":
                this.Screen.Open();
                break;
        }
    }

    private void OnTyped(ChangeEventArgs typed) => this.Screen.Type(new TitleText(typed.Value?.ToString() ?? ""));

    private void OnTitleKey(KeyboardEventArgs key)
    {
        switch (key.Key)
        {
            case "Enter":
                this.Screen.Enter();
                break;
            case "Escape":
                this.Screen.Cancel();
                break;
            case "Backspace":
                this.Screen.Backspace();
                break;
            case "Tab" when key.ShiftKey:
                this.Screen.Outdent();
                break;
            case "Tab":
                this.Screen.Indent();
                break;
        }
    }
}
