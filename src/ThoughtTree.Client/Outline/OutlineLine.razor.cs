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
    private ElementReference focusEntry;

    [Parameter]
    [EditorRequired]
    public OutlineNode Node { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public int Level { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnFocusSelected { get; set; }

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

    private string NoteId => $"note-{this.Node.Key}";

    private bool ShowsNote => this.Node.State is not NodeState.Editing && !this.Node.Note.IsEmpty();

    private string? NoteIdIfShown => this.ShowsNote ? this.NoteId : null;

    private int TabIndex => this.Node.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.Node.Mark switch
    {
        Mark.Dot => null,
        Mark.Expanded => Aria.True,
        Mark.Collapsed => Aria.False,
    };

    private bool IsSelected => this.Node.State is NodeState.Selected;

    private bool ShowsItemMenu => this.IsSelected && this.Screen.ItemMenu is ItemMenu.Open;

    private string AriaItemMenuExpanded => this.ShowsItemMenu ? Aria.True : Aria.False;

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
        if (this.ShowsItemMenu)
        {
            this.keyboardFocus.Release();
            await this.keyboardFocus.KeepOnAsync(this.focusEntry);
        }
        else if (this.Screen.KeyboardNode == this.Node.Key)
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

    private Task OnLineKey(KeyboardEventArgs pressed) => PressedKeys.Browsing(pressed) switch
    {
        BrowsingKey.AltEnter => this.ChooseFocus(),
        var key => this.Act(() => this.Browse(key)),
    };

    private Task OnLineKeyUp(KeyboardEventArgs released) => this.Act(() => this.Release(PressedKeys.Browsing(released)));

    private Task OnTitleKey(KeyboardEventArgs pressed) => this.Act(() => this.Edit(PressedKeys.Editing(pressed)));

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task OpenItemMenu() => this.Act(this.Screen.OpenItemMenu);

    private async Task CloseItemMenu()
    {
        await this.Act(this.Screen.CloseItemMenu);
        this.keyboardFocus.Release();
    }

    private async Task ChooseFocus() => await this.OnFocusSelected.InvokeAsync();

    private async Task OnItemMenuKey(KeyboardEventArgs pressed)
    {
        switch (PressedKeys.Menu(pressed))
        {
            case MenuKey.Escape or MenuKey.Tab:
                await this.CloseItemMenu();
                break;
            case MenuKey.ArrowDown or MenuKey.ArrowUp or MenuKey.Other:
                break;
        }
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
            case BrowsingKey.ContextMenu or BrowsingKey.ShiftF10:
                this.Screen.OpenItemMenu();
                break;
            case BrowsingKey.AltEnter or BrowsingKey.Other:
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
