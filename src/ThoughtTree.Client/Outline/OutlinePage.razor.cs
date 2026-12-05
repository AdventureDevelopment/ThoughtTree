using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

/// <summary>The outline screen: the tree's lines, the bottom bar and, while a title is edited, the editing toolbar (D-52, D-54, D-91).</summary>
public sealed partial class OutlinePage
{
    private ElementReference titleInput;

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.Mode == ScreenMode.Editing)
        {
            await this.titleInput.FocusAsync();
        }
    }

    private static string RowClass(RowState state) => state switch
    {
        RowState.Plain => "row",
        RowState.Selected => "row selected",
        RowState.Editing => "row editing",
    };

    private static string? Current(RowState state) => state switch
    {
        RowState.Plain => null,
        RowState.Selected or RowState.Editing => "true",
    };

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
