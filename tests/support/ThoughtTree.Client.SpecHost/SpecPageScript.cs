using Microsoft.JSInterop;

namespace ThoughtTree.Client.SpecHost;

internal static class SpecPageScript
{
    public static InvalidOperationException Missing(JSException cause) =>
        new("The spec host runs only in a page that the specs prepared with their page script 'specHost'.", cause);
}
