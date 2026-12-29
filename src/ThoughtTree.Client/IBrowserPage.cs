using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client;

public interface IBrowserPage
{
    public Task FocusWithoutRingAsync(ElementReference element);

    public Task FocusUnlessInsideAsync(ElementReference element);

    public Task FocusFirstInsideAsync(ElementReference element);

    public Task FocusLastInsideAsync(ElementReference element);

    public Task MoveFocusOntoAsync(ElementReference onto, IReadOnlyList<ElementReference> from);

    public Task ReplaceTextAsync(ElementReference field, EditorChange change);

    public Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element);

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset);

    public Task ScrollToTheEndAsync(ElementReference element);
}
