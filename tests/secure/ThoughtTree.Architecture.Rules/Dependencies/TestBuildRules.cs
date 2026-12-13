using System.Text.RegularExpressions;
using System.Xml.Linq;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-054")]
public sealed partial class TestBuildRules
{
    private const string SourceFolder = "src";

    private const string TestFolder = "tests";

    private const string BrowserAppSdk = "Microsoft.NET.Sdk.BlazorWebAssembly";

    private const string BrowserCallbackAttribute = "[JSInvokable";

    private const string NeverInProduction = "test builds and their hooks never reach the production build (docs/architecture.md section 8)";

    private static readonly string[] BuildFilePatterns = ["*.csproj", "*.props", "*.targets"];

    private static readonly string[] SourceFilePatterns = ["*.cs", "*.razor", "*.js", "*.html", "*.json", .. BuildFilePatterns];

    private static readonly IReadOnlyList<ProjectFile> TestProjectFiles = ProjectFile.All(TestFolder);

    private static readonly IReadOnlyList<string> TestProjects = TestProjectFiles.Select(project => project.Name).ToList();

    [Fact]
    public void No_source_project_references_a_test_project()
    {
        var offenders = ProjectFile.All(SourceFolder)
            .SelectMany(project => project.ProjectReferences.Intersect(TestProjects).Select(reference => $"{project.Name} -> {reference}"));

        offenders.ShouldBeEmpty(NeverInProduction);
    }

    [Fact]
    public void No_build_file_of_the_source_projects_points_into_the_test_folder()
    {
        var offenders = FilesOf(SourceFolder, BuildFilePatterns)
            .Where(file => ValuesOf(file).Any(PointsIntoTheTestFolder))
            .Select(Repository.Relative);

        offenders.ShouldBeEmpty(NeverInProduction);
    }

    [Fact]
    public void No_source_file_names_a_test_app_or_takes_calls_from_the_browser()
    {
        var testApps = TestProjectFiles.Where(project => project.Sdk == BrowserAppSdk).Select(project => project.Name).ToList();
        var offenders = FilesOf(SourceFolder, SourceFilePatterns)
            .Where(file => Names(File.ReadAllText(file), [BrowserCallbackAttribute, .. testApps]))
            .Select(Repository.Relative);

        testApps.ShouldNotBeEmpty("the spec host is a test app of its own");
        offenders.ShouldBeEmpty(NeverInProduction);
    }

    [Fact]
    public void Build_output_of_the_source_projects_holds_no_test_assembly()
    {
        var outputs = ProjectFile.All(SourceFolder).Select(project => OutputFolderOf(project.Path)).Where(Directory.Exists).ToList();
        var offenders = outputs
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            .Where(file => TestProjects.Any(test => Path.GetFileName(file).StartsWith(test + ".", StringComparison.Ordinal)))
            .Select(Repository.Relative);

        outputs.ShouldNotBeEmpty("the architecture rules build the source projects first");
        offenders.ShouldBeEmpty(NeverInProduction);
    }

    private static IEnumerable<string> FilesOf(string folder, IEnumerable<string> patterns) =>
        patterns.SelectMany(pattern => Repository.Files(folder, pattern)).Distinct();

    private static IEnumerable<string> ValuesOf(string buildFile)
    {
        var root = XDocument.Load(buildFile).Root!;
        return root.DescendantsAndSelf().SelectMany(element => element.Attributes().Select(attribute => attribute.Value)
            .Concat(element.Nodes().OfType<XText>().Select(text => text.Value)));
    }

    private static bool PointsIntoTheTestFolder(string value) =>
        TestFolderInPath().IsMatch(value.Replace('\\', '/'));

    private static bool Names(string text, IEnumerable<string> names) =>
        names.Any(name => text.Contains(name, StringComparison.Ordinal));

    [GeneratedRegex(@"(?<![\w.-])tests/")]
    private static partial Regex TestFolderInPath();

    private static string OutputFolderOf(string projectFile)
    {
        var ownOutput = new DirectoryInfo(AppContext.BaseDirectory);
        var configuration = ownOutput.Parent!.Name;
        return Path.Combine(Path.GetDirectoryName(projectFile)!, "bin", configuration, ownOutput.Name);
    }
}
