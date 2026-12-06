using YamlDotNet.RepresentationModel;

namespace ThoughtTree.Architecture.Rules.Support;

internal sealed class Workflow
{
    private Workflow(string path, YamlMappingNode root)
    {
        this.Path = path;
        this.Root = root;
        this.Triggers = ReadTriggers(Child(root, "on"));
        this.Permissions = Child(root, "permissions");
        this.Jobs = Child(root, "jobs") is YamlMappingNode jobs
            ? jobs.Children.Select(job => new WorkflowJob(Scalar(job.Key) ?? string.Empty, job.Value as YamlMappingNode ?? new YamlMappingNode(), this)).ToList()
            : [];
    }

    public string Path { get; }

    public string Name => Repository.Relative(this.Path);

    public YamlMappingNode Root { get; }

    public IReadOnlySet<string> Triggers { get; }

    public YamlNode? Permissions { get; }

    public IReadOnlyList<WorkflowJob> Jobs { get; }

    public static IReadOnlyList<Workflow> All() =>
        Files().Select(Load).ToList();

    public static IReadOnlyList<string> Files()
    {
        var folder = System.IO.Path.Combine(".github", "workflows");
        return Repository.Files(folder, "*.yml").Concat(Repository.Files(folder, "*.yaml")).Order(StringComparer.Ordinal).ToList();
    }

    public static Workflow Load(string path) => Parse(File.ReadAllText(path), path);

    public static Workflow Parse(string text, string path = "sample.yml")
    {
        var stream = new YamlStream();
        using var reader = new StringReader(text);
        stream.Load(reader);
        if (stream.Documents.Count != 1 || stream.Documents[0].RootNode is not YamlMappingNode root)
        {
            throw new InvalidDataException($"{path}: expected exactly one YAML document with a mapping at its root");
        }

        return new Workflow(path, root);
    }

    public static bool GrantsWrite(YamlNode? permissions, string scope) => permissions switch
    {
        null => true,
        YamlScalarNode scalar => scalar.Value is "write-all",
        YamlMappingNode mapping => Scalar(Child(mapping, scope)) is "write",
        _ => true,
    };

    public static YamlNode? Child(YamlNode? node, string key) =>
        node is YamlMappingNode mapping && mapping.Children.TryGetValue(new YamlScalarNode(key), out var value) ? value : null;

    public static string? Scalar(YamlNode? node) => (node as YamlScalarNode)?.Value;

    private static HashSet<string> ReadTriggers(YamlNode? on) => on switch
    {
        YamlScalarNode scalar when scalar.Value is not null => [scalar.Value],
        YamlSequenceNode sequence => sequence.Children.Select(Scalar).OfType<string>().ToHashSet(StringComparer.Ordinal),
        YamlMappingNode mapping => mapping.Children.Keys.Select(Scalar).OfType<string>().ToHashSet(StringComparer.Ordinal),
        _ => [],
    };
}

internal sealed class WorkflowJob(string id, YamlMappingNode node, Workflow workflow)
{
    public string Id { get; } = id;

    public YamlMappingNode Node { get; } = node;

    public Workflow Workflow { get; } = workflow;

    public YamlNode? EffectivePermissions => Workflow.Child(this.Node, "permissions") ?? this.Workflow.Permissions;

    public bool CanRequestIdToken => Workflow.GrantsWrite(this.EffectivePermissions, "id-token");

    public string? Environment => Workflow.Child(this.Node, "environment") switch
    {
        YamlScalarNode scalar => scalar.Value,
        YamlMappingNode mapping => Workflow.Scalar(Workflow.Child(mapping, "name")),
        _ => null,
    };

    public string? Calls => Workflow.Scalar(Workflow.Child(this.Node, "uses"));

    public IReadOnlyList<WorkflowStep> Steps => Workflow.Child(this.Node, "steps") is YamlSequenceNode steps
        ? steps.Children.OfType<YamlMappingNode>().Select(stepNode => new WorkflowStep(stepNode)).ToList()
        : [];

    public override string ToString() => $"{this.Workflow.Name}: job {this.Id}";
}

internal sealed class WorkflowStep(YamlMappingNode node)
{
    public YamlMappingNode Node { get; } = node;

    public string? Uses => Workflow.Scalar(Workflow.Child(this.Node, "uses"));

    public string? Run => Workflow.Scalar(Workflow.Child(this.Node, "run"));

    public string? With(string input) => Workflow.Scalar(Workflow.Child(Workflow.Child(this.Node, "with"), input));

    public bool HasWith(string input) => Workflow.Child(Workflow.Child(this.Node, "with"), input) is not null;
}
