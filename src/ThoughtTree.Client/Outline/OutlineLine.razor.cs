using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlineLine
{
    private const string InsideCountSign = "+";

    private readonly KeyboardFocus keyboardFocus = new();
    private ElementReference lineElement;
    private ElementReference titleInput;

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

    private string ChildListClass => int.IsEvenInteger(this.ChildLevel) ? "children at-even-level" : "children at-odd-level";

    private bool ShowsChildren => this.Node.Children.Count > 0;

    private bool IsCollapsed => this.Node.Mark is Mark.Collapsed;

    private string InsideCount => InsideCountSign + this.Node.Inside.Value.ToString(CultureInfo.InvariantCulture);

    private bool IsUntitled => this.Node.Title.IsEmpty();

    private string TitleId => $"title-{this.Node.Key}";

    private int TabIndex => this.Node.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.Node.Mark switch
    {
        Mark.Dot => null,
        Mark.Expanded => Aria.True,
        Mark.Collapsed => Aria.False,
    };

    private string AriaSelected => this.Node.State switch
    {
        NodeState.Plain => Aria.False,
        NodeState.Selected or NodeState.Editing => Aria.True,
    };

    private string NodeClass => this.Node.State switch
    {
        NodeState.Plain => "node",
        NodeState.Selected => "node selected",
        NodeState.Editing => "node editing",
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.FocusedNode == this.Node.Key)
        {
            await this.keyboardFocus.KeepOnAsync(this.FocusedElement());
        }
        else
        {
            this.keyboardFocus.Release();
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
                this.Screen.PressEnter();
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
