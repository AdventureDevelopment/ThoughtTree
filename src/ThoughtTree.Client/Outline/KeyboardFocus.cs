using Microsoft.AspNetCore.Components;

namespace ThoughtTree.Client.Outline;

public sealed class KeyboardFocus
{
    private ElementReference? holder;

    public static async Task MoveToAsync(ElementReference element) => await element.FocusAsync();

    public async Task KeepOnAsync(ElementReference element)
    {
        if (this.holder is null)
        {
            this.holder = element;
            await MoveToAsync(element);
        }
    }

    public void Release() => this.holder = null;
}
