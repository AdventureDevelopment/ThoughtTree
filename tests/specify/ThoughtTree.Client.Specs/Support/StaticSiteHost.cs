using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>Serves the referenced WebAssembly site on a free local port with the headers of its staticwebapp.config.json, the import map hash filled in as the publish step fills it (ADR-045).</summary>
public sealed partial class StaticSiteHost : IAsyncDisposable
{
    private const string ImportMapHashPlaceholder = "{importmap-hash}";

    private readonly WebApplication app;

    private StaticSiteHost(WebApplication app, Uri address)
    {
        this.app = app;
        this.Address = address;
    }

    public Uri Address { get; }

    public static async Task<StaticSiteHost> StartAsync()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(StaticSiteHost).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = Environments.Development,
        });
        builder.WebHost.UseStaticWebAssets();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();
        var headers = new Dictionary<string, string>();
        app.Use(async (context, next) =>
        {
            foreach (var (name, value) in headers)
            {
                context.Response.Headers[name] = value;
            }

            await next(context).ConfigureAwait(false);
        });
        app.MapStaticAssets();
        app.MapFallbackToFile("index.html");
        await app.StartAsync().ConfigureAwait(false);

        var address = new Uri(app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First());
        foreach (var (name, value) in await SiteHeadersAsync(address).ConfigureAwait(false))
        {
            headers[name] = value;
        }

        return new StaticSiteHost(app, address);
    }

    public async ValueTask DisposeAsync() => await this.app.DisposeAsync().ConfigureAwait(false);

    private static async Task<Dictionary<string, string>> SiteHeadersAsync(Uri address)
    {
        using var client = new HttpClient { BaseAddress = address };
        var page = await client.GetStringAsync(new Uri("index.html", UriKind.Relative)).ConfigureAwait(false);
        var importMap = ImportMap().Match(page).Groups[1].Value;
        var importMapHash = "sha256-" + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(importMap)));

        using var config = JsonDocument.Parse(await client.GetStringAsync(new Uri("staticwebapp.config.json", UriKind.Relative)).ConfigureAwait(false));
        return config.RootElement.GetProperty("globalHeaders").EnumerateObject()
            .ToDictionary(header => header.Name, header => header.Value.GetString()!.Replace(ImportMapHashPlaceholder, importMapHash, StringComparison.Ordinal));
    }

    [GeneratedRegex("<script type=\"importmap\">(.*?)</script>", RegexOptions.Singleline)]
    private static partial Regex ImportMap();
}
