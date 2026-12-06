using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlineLine
{
    private const string AriaTrue = "true";
    private const string AriaFalse = "false";
    private const string InsideCountSign = "+";

    private ElementReference lineElement;
    private ElementReference titleInput;
    private bool holdsFocus;

    [Parameter]
    [EditorRequired]
    public OutlineNode Node { get; set; } = default!;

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

    private bool HasChildren => this.Node.Children.Count > 0;

    private bool IsCollapsed => this.Node.Branch is NodeBranch.Collapsed;

    private string InsideCount => InsideCountSign + this.Node.Inside.Value.ToString(CultureInfo.InvariantCulture);

    private bool IsUntitled => this.Node.Title.IsEmpty();

    private string TitleId => $"title-{this.Node.Key}";

    private int TabIndex => this.Node.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.Node.Branch switch
    {
        NodeBranch.None => null,
        NodeBranch.Expanded => AriaTrue,
        NodeBranch.Collapsed => AriaFalse,
    };

    private string AriaSelected => this.Node.State switch
    {
        NodeState.Plain => AriaFalse,
        NodeState.Selected or NodeState.Editing => AriaTrue,
    };

    private string NodeClass => this.Node.State switch
    {
        NodeState.Plain => "node",
        NodeState.Selected => "node selected",
        NodeState.Editing => "node editing",
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var isTarget = this.Screen.FocusedNode == this.Node.Key;
        var gainsFocus = isTarget && !this.holdsFocus;
        this.holdsFocus = isTarget;
        if (gainsFocus)
        {
            await this.FocusedElement().FocusAsync();
        }
    }

    private ElementReference FocusedElement() => this.Node.State switch
    {
        NodeState.Editing => this.titleInput,
        NodeState.Plain or NodeState.Selected => this.lineElement,
    };

    private Task Tap() => this.Act(() => this.Screen.Tap(this.Node.Key));

    private Task Toggle() => this.Act(() => this.Screen.Toggle(this.Node.Key));

    private Task Leave() => this.Act(() => this.Screen.Leave(this.Node.Key));

    private Task OnTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.Type(new TitleText(typed.Value?.ToString() ?? "")));

    private Task OnLineKey(KeyboardEventArgs pressed) => this.Act(() => this.Browse(PressedKeys.Browsing(pressed)));

    private Task OnLineKeyUp(KeyboardEventArgs released) => this.Act(() => this.Release(PressedKeys.Browsing(released)));

    private Task OnTitleKey(KeyboardEventArgs pressed) => this.Act(() => this.Edit(PressedKeys.Editing(pressed)));

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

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
                this.Screen.ExpandOrSelectFirstChild();
                break;
            case BrowsingKey.ArrowLeft:
                this.Screen.CollapseOrSelectParent();
                break;
            case BrowsingKey.Home:
                this.Screen.SelectFirst();
                break;
            case BrowsingKey.End:
                this.Screen.SelectLast();
                break;
            case BrowsingKey.Enter:
                this.Screen.PressEnterOnLine();
                break;
            case BrowsingKey.Other:
                break;
        }
    }

    private void Release(BrowsingKey key)
    {
        if (key is BrowsingKey.Enter)
        {
            this.Screen.ReleaseEnter();
        }
    }

    private void Edit(EditingKey key)
    {
        switch (key)
        {
            case EditingKey.Escape:
                this.Screen.Cancel();
                break;
            case EditingKey.Backspace:
                this.Screen.Backspace();
                break;
            case EditingKey.Tab:
                this.Screen.TabFromTitleField();
                break;
            case EditingKey.ShiftTab:
                this.Screen.ShiftTabFromTitleField();
                break;
            case EditingKey.Other:
                break;
        }
    }
}
