using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public static partial class MessageOnThePage
{
    public static async Task<string> TextOfAsync(ScreenMessage message, string language)
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language);
        await using var app = new ComposedApp(Features.All);
        await app.StartAsync();
        app.Give(EndedWork.With(message));
        return WebUtility.HtmlDecode(Tag().Replace(await app.DrawAsync<MessageArea>([]), "")).Trim();
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex Tag();
}
