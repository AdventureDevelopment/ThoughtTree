namespace ThoughtTree.Architecture.Rules.Support;

internal static class SourceProjects
{
    public const string DomainProject = "ThoughtTree.Domain";
    public const string ContractsProject = "ThoughtTree.Contracts";
    public const string ClientAppProject = "ThoughtTree.Client.App";
    public const string ClientProject = "ThoughtTree.Client";
    public const string TrialAppProject = "ThoughtTree.Client.Trial.App";
    public const string TrialProject = "ThoughtTree.Client.Trial";
    public const string ServerCoreProject = "ThoughtTree.Server.Core";
    public const string ServerProject = "ThoughtTree.Server";

    public const string ClientAdapters = "ThoughtTree.Client.Adapters";

    public const string TrialAdapters = "ThoughtTree.Client.Trial.Adapters";

    public const string ServerEndpoints = "ThoughtTree.Server.Endpoints";

    public const string ServerStores = "ThoughtTree.Server.Stores";

    public static readonly IReadOnlyList<string> All = [DomainProject, ContractsProject, ClientAppProject, ClientProject, TrialAppProject, TrialProject, ServerCoreProject, ServerProject];

    public static readonly IReadOnlyDictionary<string, IReadOnlySet<string>> AllowedReferences =
        new Dictionary<string, IReadOnlySet<string>>
        {
            [DomainProject] = new HashSet<string>(),
            [ContractsProject] = new HashSet<string>(),
            [ClientAppProject] = new HashSet<string> { DomainProject, ContractsProject },
            [ClientProject] = new HashSet<string> { ClientAppProject, ContractsProject },
            [TrialAppProject] = new HashSet<string> { DomainProject },
            [TrialProject] = new HashSet<string> { TrialAppProject },
            [ServerCoreProject] = new HashSet<string> { ContractsProject },
            [ServerProject] = new HashSet<string> { ServerCoreProject, ContractsProject },
        };
}
