using System.Reflection;
using System.Reflection.Emit;
using LambdaTale;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
public sealed class NamingPartsAndBrowsersSpecs
{
    [Scenario]
    [InlineData("mark-arrow", "mark-arrow")]
    [InlineData("note-tool-bold", "note-tool-bold")]
    [InlineData("my secret", "unknown")]
    [InlineData("", "unknown")]
    public void D_205_Only_a_test_id_of_the_catalogue_names_a_part(string reported, string expected)
    {
        var word = LogWord.Empty;

        "When the page reports a part"
            .x(() => word = PartWords.Of(reported));

        "Then the log has its test id, or says that it does not know the part"
            .x(() => word.Text.ShouldBe(expected));
    }

    [Scenario]
    [InlineData("Mozilla/5.0 (Linux; Android 16; Pixel) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0 Mobile Safari/537.36", 5, 412, "android phone chrome")]
    [InlineData("Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/26.0 Safari/605.1.15", 5, 820, "ios tablet safari")]
    [InlineData("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:140.0) Gecko/20100101 Firefox/140.0", 0, 1080, "windows desktop firefox")]
    [InlineData("something else", 0, 1080, "unknown desktop unknown")]
    public void D_205_Of_the_browser_only_the_families_are_named(string agent, int touchPoints, double shortSide, string expected)
    {
        var facts = PageFacts.NotKnown;

        "When the browser describes itself"
            .x(() => facts = new BrowserFacts(agent, touchPoints, shortSide).ToPageFacts(null));

        "Then the log has platform, kind of screen and browser"
            .x(() => $"{facts.Platform} {facts.Screen} {facts.Browser}".ShouldBe(expected));
    }
    [Scenario]
    [InlineData("TypeError", "TypeError")]
    [InlineData("QuotaExceededError", "QuotaExceededError")]
    [InlineData("MySecretError", "unknown")]
    [InlineData("", "unknown")]
    public void D_205_Only_a_standard_name_of_a_script_error_is_named(string reported, string expected)
    {
        var word = LogWord.Empty;

        "When a script fails"
            .x(() => word = ErrorTypes.OfScript(reported));

        "Then the log has the standard name, or says that it does not know the error"
            .x(() => word.Text.ShouldBe(expected));
    }

    [Scenario]
    [InlineData("1.0.0+0123456789abcdef", "0123456", "true", "aot")]
    [InlineData("1.0.0+0123456789abcdef", "0123456", "false", "interpreted")]
    [InlineData("1.0.0", "unknown", "", "interpreted")]
    public void D_205_The_build_is_named_by_its_commit_and_how_it_runs(string version, string commit, string compiledAhead, string runs)
    {
        AppBuild build = default!;

        "When the app is loaded"
            .x(() => build = AppBuilds.Of(AppWith(version, compiledAhead), "https://localhost/"));

        "Then the log has the first signs of the commit and the way it runs"
            .x(() => $"{build.Commit} {build.Runs}".ShouldBe($"{commit} {runs}"));
    }

    private static AssemblyBuilder AppWith(string version, string compiledAhead) =>
        AssemblyBuilder.DefineDynamicAssembly(
            new AssemblyName("App"),
            AssemblyBuilderAccess.Run,
            [
                new CustomAttributeBuilder(typeof(AssemblyInformationalVersionAttribute).GetConstructor([typeof(string)])!, [version]),
                new CustomAttributeBuilder(typeof(AssemblyMetadataAttribute).GetConstructor([typeof(string), typeof(string)])!, ["RunAOTCompilation", compiledAhead]),
            ]);
}
