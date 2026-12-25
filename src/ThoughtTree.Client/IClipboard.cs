using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client;

public interface IClipboard
{
    public Task<CopyOutcome> CopyTextOfAsync(ElementReference field);

    public Task ShowTheEndOfAsync(ElementReference field);
}
