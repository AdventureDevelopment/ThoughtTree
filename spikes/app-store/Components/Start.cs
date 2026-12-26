using AppStore.Shared;
using Microsoft.JSInterop;

namespace AppStore.Components;

/// "?items=1000" starts the measurement: that many items, storage in memory; "&screen=off" draws nothing; "?without=import" takes an entry off the list of the Fluxor version.
public sealed record Start(int? Items, bool Screen, string? Without)
{
    public static Start From(string address)
    {
        var query = new Uri(address).Query.TrimStart('?').Split('&').Select(part => part.Split('=')).Where(part => part.Length == 2).ToDictionary(part => part[0], part => part[1]);
        return new Start(query.TryGetValue("items", out var items) ? int.Parse(items) : null, query.GetValueOrDefault("screen") != "off", query.GetValueOrDefault("without"));
    }

    public Ports Ports(IJSRuntime js) => this.Items is { } items ? new Memory(items).Ports() : new Browser(js).Ports();
}
