using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlineLine
{
    private const string AriaTrue = "true";
    private const string AriaFalse = "false";

    private ElementReference lineElement;
    private ElementReference titleInput;
    private bool holdsFocus;
    private bool tabsToToolbar;

    [Parameter]
    [EditorRequired]
    public OutlineRow Row { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public int Level { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private int ChildLevel => this.Level + 1;

    private string BranchClass => int.IsEvenInteger(this.ChildLevel) ? "branch at-even-level" : "branch at-odd-level";

    private bool HasChildren => this.Row.Children.Count > 0;

    private bool IsUntitled => this.Row.Title.IsEmpty();

    private string TitleId => $"title-{this.Row.Key}";

    private int TabIndex => this.Row.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.HasChildren ? AriaTrue : null;

    private string AriaSelected => this.Row.State switch
    {
        RowState.Plain => AriaFalse,
        RowState.Selected or RowState.Editing => AriaTrue,
    };

    private string RowClass => this.Row.State switch
    {
        RowState.Plain => "row",
        RowState.Selected => "row selected",
        RowState.Editing => "row editing",
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var isTarget = this.Screen.FocusedRow == this.Row.Key;
        var gainsFocus = isTarget && !this.holdsFocus;
        this.holdsFocus = isTarget;
        if (gainsFocus)
        {
            await this.FocusedElement().FocusAsync();
        }
    }

    private ElementReference FocusedElement() => this.Row.State switch
    {
        RowState.Editing => this.titleInput,
        RowState.Plain or RowState.Selected => this.lineElement,
    };

    private Task Tap() => this.Act(() => this.Screen.Tap(this.Row.Key));

    private Task Leave() => this.Act(this.LeaveUnlessTabbedToToolbar);

    private Task OnTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.Type(new TitleText(typed.Value?.ToString() ?? "")));

    private Task OnLineKey(KeyboardEventArgs pressed) => this.Act(() => this.Browse(PressedKeys.Browsing(pressed)));

    private Task OnTitleKey(KeyboardEventArgs pressed) => this.Act(() => this.Edit(PressedKeys.Editing(pressed)));

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private void LeaveUnlessTabbedToToolbar()
    {
        if (this.tabsToToolbar)
        {
            this.tabsToToolbar = false;
            return;
        }

        this.Screen.Leave(this.Row.Key);
    }

    private void Browse(BrowsingKey key)
    {
        switch (key)
        {
            case BrowsingKey.ArrowDown:
                this.Screen.SelectBelow();
                break;
            case BrowsingKey.ArrowUp:
                this.Screen.SelectAbove();
                break;
            case BrowsingKey.ArrowRight:
                this.Screen.SelectFirstChild();
                break;
            case BrowsingKey.ArrowLeft:
                this.Screen.SelectParent();
                break;
            case BrowsingKey.Home:
                this.Screen.SelectFirst();
                break;
            case BrowsingKey.End:
                this.Screen.SelectLast();
                break;
            case BrowsingKey.Enter:
                this.Screen.Open();
                break;
            case BrowsingKey.Other:
                break;
        }
    }

    private void Edit(EditingKey key)
    {
        switch (key)
        {
            case EditingKey.Enter:
                this.Screen.Enter();
                break;
            case EditingKey.Escape:
                this.Screen.Cancel();
                break;
            case EditingKey.Backspace:
                this.Screen.Backspace();
                break;
            case EditingKey.Tab:
                this.tabsToToolbar = true;
                break;
            case EditingKey.Other:
                break;
        }
    }
}
