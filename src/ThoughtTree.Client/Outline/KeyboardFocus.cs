using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed class KeyboardFocus
{
    private readonly IBrowserPage browser;
    private ElementReference? holder;

    public KeyboardFocus(IBrowserPage browser) => this.browser = browser;

    public async Task MoveToAsync(ElementReference element)
    {
        this.holder = element;
        await element.FocusAsync();
    }

    public async Task MoveWithoutRingAsync(ElementReference element)
    {
        this.holder = element;
        await this.browser.FocusWithoutRingAsync(element);
    }

    public async Task KeepOnAsync(ElementReference element)
    {
        if (this.holder is not { } held || held.Id != element.Id)
        {
            await this.MoveToAsync(element);
        }
    }

    public async Task KeepInsideAsync(ElementReference element)
    {
        if (this.holder is not { } held || held.Id != element.Id)
        {
            this.holder = element;
            await this.browser.FocusUnlessInsideAsync(element);
        }
    }

    public Task GoRoundToTheFirstInsideAsync(ElementReference element) => this.browser.FocusFirstInsideAsync(element);

    public Task GoRoundToTheLastInsideAsync(ElementReference element) => this.browser.FocusLastInsideAsync(element);

    public void Release() => this.holder = null;

    public async Task LeaveOntoAsync(ElementReference onto, params ElementReference[] from)
    {
        var lastHolder = this.holder;
        this.Release();
        if (lastHolder is { } held && from.Any(element => element.Id == held.Id))
        {
            await this.browser.MoveFocusOntoAsync(onto, from);
        }
    }
}
