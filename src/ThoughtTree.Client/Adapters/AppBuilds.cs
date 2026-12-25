using System.Reflection;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public static class AppBuilds
{
    private const char BeforeTheCommit = '+';

    private const int ShownSigns = 7;

    private const string AotSetting = "RunAOTCompilation";

    private static readonly LogWord Aot = LogWord.Of("aot");

    private static readonly LogWord Interpreted = LogWord.Of(nameof(Interpreted));

    public static AppBuild Of(Assembly app, string address) => new(AppPlaces.Of(new Uri(address).Host), CommitOf(app), RunsOf(app));

    private static LogWord CommitOf(Assembly app) =>
        app.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split(BeforeTheCommit) is [_, { Length: >= ShownSigns } commit]
            ? LogWord.Of(commit[..ShownSigns])
            : LogWord.Unknown;

    private static LogWord RunsOf(Assembly app) =>
        app.GetCustomAttributes<AssemblyMetadataAttribute>().Any(setting => setting.Key == AotSetting && bool.TryParse(setting.Value, out var isOn) && isOn) ? Aot : Interpreted;
}
