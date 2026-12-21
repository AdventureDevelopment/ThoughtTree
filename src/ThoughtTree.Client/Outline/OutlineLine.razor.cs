using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Focus;

namespace ThoughtTree.Client.Outline;

public sealed partial class OutlineLine
{
    private const string InsideCountSign = "+";
    private const string NoteClasses = "node-note formatted-note";

    private ElementReference lineElement;
    private ElementReference titleInput;
    private ElementReference focusEntry;
    private ElementReference openLinkEntry;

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

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IBrowserPage Page { get; set; } = default!;

    private int ChildLevel => ChildList.LevelBelow(this.Level);

    private string ChildListClass => ChildList.ClassBelow(this.Level);

    private bool ShowsChildren => this.Node.Children.Count > 0;

    private bool IsCollapsed => this.Node.Mark is Mark.Collapsed;

    private string InsideCount => InsideCountSign + this.Node.Inside.Value.ToString(CultureInfo.InvariantCulture);

    private bool IsEdited => this.Node.IsEdited();

    private bool IsUntitled => this.Node.Title.IsEmpty();

    private string TitleId => $"title-{this.Node.Key}";

    private string NoteId => $"note-{this.Node.Key}";

    private bool ShowsNote => !this.IsEdited && this.Node.FormattedNote.Count > 0;

    private string? NoteIdIfShown => this.ShowsNote ? this.NoteId : null;

    private string NoteClass => this.Node.Notes switch
    {
        ShownNotes.FirstLine => NoteClasses + " note-first-line",
        ShownNotes.Full => NoteClasses,
    };

    private int TabIndex => this.Node.Key == this.Screen.TabStop ? 0 : -1;

    private string? AriaExpanded => this.Node.Mark switch
    {
        Mark.Dot => null,
        Mark.Expanded => Aria.True,
        Mark.Collapsed => Aria.False,
    };

    private bool IsSelected => this.Node.State is NodeState.Selected;

    private NodeLook Look => NodeLook.Of(this.Node.State);

    private bool ShowsMenuButton => this.Look.ShowsMenuButton;

    private bool ShowsItemMenu => this.IsSelected && this.Screen.ItemMenu.IsOpen();

    private ItemMenu ItemMenuOfLine => this.ShowsItemMenu ? this.Screen.ItemMenu : ItemMenu.Closed;

    private bool OffersOpenLink => this.Screen.ItemMenu.LinkToOpen is not null;

    private LinkAnchor OpenLinkAnchor => this.Screen.ItemMenu.LinkToOpen is { } link ? LinkAnchor.To(link, this.Navigation) : LinkAnchor.None;

    private string AriaSelected => this.Look.AriaSelected;

    private string NodeClass => this.Look.Class;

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
        KeyboardTarget.ItemMenu => this.Screen.ItemMenu.Highlighted?.Match(() => this.focusEntry, _ => this.openLinkEntry) ?? this.focusEntry,
    };

    private Task OnTitleCommand(TitleCommandEventArgs pressed) => this.Page.ReplaceTextAsync(this.titleInput, pressed.Change);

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
            case MenuKey.ArrowDown:
                await this.Act(this.Screen.HighlightNextEntry);
                break;
            case MenuKey.ArrowUp:
                await this.Act(this.Screen.HighlightPreviousEntry);
                break;
            case MenuKey.Other:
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
