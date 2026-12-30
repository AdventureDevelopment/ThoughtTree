using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public static partial class MessageOnThePage
{
    public static async Task<string> TextOfAsync(ScreenMessage message, string language)
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
        await using var services = new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
        var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(MessageArea.Message)] = message });
        var html = await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<MessageArea>(parameters)).ToHtmlString());
        return WebUtility.HtmlDecode(Tag().Replace(html, "")).Trim();
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex Tag();
}
