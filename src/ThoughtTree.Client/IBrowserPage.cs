using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client;

public interface IBrowserPage
{
    public Task GoBackAsync();

    public Task LeaveFieldAsync(ElementReference field);

    public Task<ScrollOffset> ScrollOffsetOfAsync(ElementReference element);

    public Task ScrollToAsync(ElementReference element, ScrollOffset offset);
}
