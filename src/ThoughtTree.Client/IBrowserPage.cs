using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client;

public interface IBrowserPage
{
    public Task FocusWithoutRingAsync(ElementReference element);

    public Task FocusUnlessInsideAsync(ElementReference element);

    public Task MoveFocusOntoAsync(ElementReference onto, IReadOnlyList<ElementReference> from);

    public Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element);

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset);
}
