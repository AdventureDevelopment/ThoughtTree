using System.Web;
using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Focus;

public static class FocusAddress
{
    private const string Parameter = "focus";

    public static NodeKey? In(string address) =>
        HttpUtility.ParseQueryString(new Uri(address).Query)[Parameter] is { Length: > 0 } key ? new NodeKey(key) : null;

    public static string Of(NavigationManager navigation, NodeKey node) => navigation.GetUriWithQueryParameter(Parameter, node.Value);
}
