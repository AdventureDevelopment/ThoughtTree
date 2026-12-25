using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client;

public interface IClipboard
{
    public Task<CopyOutcome> CopyTextOfAsync(ElementReference field);
}
