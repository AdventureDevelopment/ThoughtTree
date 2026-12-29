using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed partial class ItemMenuPopover : IItemMenuEntryVisitor<Task>
{
    [Parameter]
    [EditorRequired]
    public ItemMenu Menu { get; set; } = ItemMenu.Closed;

    [Parameter]
    [EditorRequired]
    public EventCallback<Action> OnAction { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnFocusSelected { get; set; }

    [Inject]
    private OutlineScreen Screen { get; set; } = default!;

    [Inject]
    private FileImport FileImport { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    public Task VisitFocus() => this.OnFocusSelected.InvokeAsync();

    public Task VisitOpenLink(LinkTarget target) => this.Close();

    public Task VisitOffered(IUserCommand command) => this.Act(() => this.Screen.Give(command));

    public Task VisitImport() => this.OpenPickerDuringTheTap();

    private KeyboardHold HoldOf(ItemMenuEntry entry) => entry == this.Menu.Highlighted ? KeyboardHold.Held : KeyboardHold.Free;

    private Task Act(Action action) => this.OnAction.InvokeAsync(action);

    private Task Choose(ItemMenuEntry entry) => entry.Accept(this);

    private async Task OpenPickerDuringTheTap()
    {
        var chosen = this.FileImport.ChooseAsync();
        await this.Close();
        await chosen;
    }

    private Task Close() => this.Act(this.Screen.CloseItemMenu);

    private Task OnKey(KeyboardEventArgs pressed) => PressedKeys.Menu(pressed) switch
    {
        MenuKey.Escape or MenuKey.Tab => this.Close(),
        MenuKey.ArrowDown => this.Act(this.Screen.HighlightNextEntry),
        MenuKey.ArrowUp => this.Act(this.Screen.HighlightPreviousEntry),
        MenuKey.Other => Task.CompletedTask,
    };
}
