using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlineLine
{
    private const string InsideCountSign = "+";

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
    private KeyboardFocus Keyboard { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    private int ChildLevel => ChildList.LevelBelow(this.Level);

    private string ChildListClass => ChildList.ClassBelow(this.Level);

    private bool ShowsChildren => this.Node.Children.Count > 0;

    private bool IsCollapsed => this.Node.Mark is Mark.Collapsed;

    private string InsideCount => InsideCountSign + this.Node.Inside.Value.ToString(CultureInfo.InvariantCulture);

    private bool IsUntitled => this.Node.Title.IsEmpty();

    private string TitleId => $"title-{this.Node.Key}";

    private string NoteId => $"note-{this.Node.Key}";

    private bool ShowsNote => this.Node.State is not NodeState.Editing && !this.Node.Note.IsEmpty();

    private string? NoteIdIfShown => this.ShowsNote ? this.NoteId : null;

    private string NoteClass => this.Node.Notes switch
    {
        ShownNotes.FirstLine => "node-note note-first-line",
        ShownNotes.Full => "node-note",
    };

    private int TabIndex => this.Node.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.Node.Mark switch
    {
        Mark.Dot => null,
        Mark.Expanded => Aria.True,
        Mark.Collapsed => Aria.False,
    };

    private bool IsSelected => this.Node.State is NodeState.Selected;

    private bool ShowsMenuButton => this.Node.State is NodeState.Selected or NodeState.Lifted;

    private bool ShowsItemMenu => this.IsSelected && this.Screen.ItemMenu is ItemMenu.Open;

    private ItemMenu ItemMenuOfLine => this.ShowsItemMenu ? ItemMenu.Open : ItemMenu.Closed;

    private string AriaSelected => this.Node.State switch
    {
        NodeState.Plain or NodeState.LandingAbove or NodeState.LandingInside or NodeState.LandingBelow => Aria.False,
        NodeState.Selected or NodeState.Editing or NodeState.Lifted => Aria.True,
    };

    private string NodeClass => this.Node.State switch
    {
        NodeState.Plain => "node",
        NodeState.Selected => "node selected",
        NodeState.Editing => "node editing",
        NodeState.Lifted => "node selected lifted",
        NodeState.LandingAbove => "node landing-above",
        NodeState.LandingInside => "node landing-inside",
        NodeState.LandingBelow => "node landing-below",
    };

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (this.Screen.KeyboardNode == this.Node.Key)
        {
            await this.Keyboard.KeepOnAsync(this.ElementFor(this.Screen.KeyboardTarget));
        }
        else
        {
            this.Keyboard.Release();
        }
    }

    private ElementReference ElementFor(KeyboardTarget target) => target switch
    {
        KeyboardTarget.Line => this.lineElement,
        KeyboardTarget.Title => this.titleInput,
        KeyboardTarget.ItemMenu => this.focusEntry,
    };

    private Task Tap() => this.Act(() => this.Screen.Tap(this.Node.Key));

    private Task Toggle() => this.Act(() => this.Screen.Toggle(this.Node.Key));

    private Task Leave() => this.Act(() => this.Screen.Leave(this.Node.Key));

    private Task OnTyped(ChangeEventArgs typed) => this.Act(() => this.Screen.Type(new TitleText(typed.Value?.ToString() ?? "")));

    private Task OnLineKey(KeyboardEventArgs pressed) => PressedKeys.Browsing(pressed) switch
    {
        BrowsingKey.ArrowDown => this.Act(this.Screen.SelectBelow),
        BrowsingKey.ArrowUp => this.Act(this.Screen.SelectAbove),
        BrowsingKey.ArrowRight => this.Act(this.Screen.ExpandOrSelectFirstChild),
        BrowsingKey.ArrowLeft => this.Act(this.Screen.CollapseOrSelectParent),
        BrowsingKey.Home => this.Act(this.Screen.SelectFirst),
        BrowsingKey.End => this.Act(this.Screen.SelectLast),
        BrowsingKey.Enter => this.Act(this.Screen.PressEnter),
        BrowsingKey.AltEnter => this.ChooseFocus(),
        BrowsingKey.ContextMenu or BrowsingKey.ShiftF10 => this.OpenItemMenu(),
        BrowsingKey.Other => Task.CompletedTask,
    };

    private Task OnLineKeyUp(KeyboardEventArgs released) => this.Act(() => this.Release(PressedKeys.Browsing(released)));

    private Task OnTitleKey(KeyboardEventArgs pressed) => PressedKeys.Editing(pressed) switch
    {
        EditingKey.Escape => this.Act(this.Screen.Cancel),
        EditingKey.Backspace => this.Act(this.Screen.Backspace),
        EditingKey.Tab => this.Act(this.Screen.TabFromTitleField),
        EditingKey.ShiftTab => this.Act(this.Screen.ShiftTabFromTitleField),
        EditingKey.AltEnter => this.ChooseFocus(),
        EditingKey.ContextMenu or EditingKey.ShiftF10 => this.OpenItemMenu(),
        EditingKey.Other => Task.CompletedTask,
    };

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task OpenItemMenu() => this.Act(this.Screen.OpenItemMenu);

    private Task CloseItemMenu() => this.Act(this.Screen.CloseItemMenu);

    private Task ChooseFocus() => this.OnFocusSelected.InvokeAsync();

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

    private void Release(BrowsingKey key)
    {
        if (key is BrowsingKey.Enter)
        {
            this.Screen.ReleaseEnter();
        }
    }
}
