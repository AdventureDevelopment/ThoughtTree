using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public sealed record BrowserFacts(string Agent, int TouchPoints, double ShortSide)
{
    private const string MacAgent = "Macintosh";

    private const int SeveralFingers = 2;

    private const int PhoneUpTo = 600;

    private const int TabletUpTo = 1024;

    private static readonly LogWord Ios = LogWord.Of("ios");

    private static readonly LogWord Chrome = LogWord.Of("chrome");

    private static readonly LogWord Firefox = LogWord.Of("firefox");

    private static readonly (string InTheAgent, LogWord Word)[] Platforms =
    [
        ("Android", LogWord.Of("android")),
        ("iPhone", Ios),
        ("iPad", Ios),
        ("Windows", LogWord.Of("windows")),
        (MacAgent, LogWord.Of("macos")),
        ("Linux", LogWord.Of("linux")),
    ];

    private static readonly (string InTheAgent, LogWord Word)[] Browsers =
    [
        ("Edg", LogWord.Of("edge")),
        ("Firefox", Firefox),
        ("FxiOS", Firefox),
        ("Chrome", Chrome),
        ("CriOS", Chrome),
        ("Safari", LogWord.Of("safari")),
    ];

    private static readonly LogWord Phone = LogWord.Of(nameof(Phone));

    private static readonly LogWord Tablet = LogWord.Of(nameof(Tablet));

    private static readonly LogWord Desktop = LogWord.Of(nameof(Desktop));

    public PageFacts ToPageFacts(PageOpening? opening) => new(this.Platform(), this.Screen(), this.FirstIn(Browsers), opening);

    private LogWord Platform() => this.Agent.Contains(MacAgent, StringComparison.Ordinal) && this.TouchPoints >= SeveralFingers ? Ios : this.FirstIn(Platforms);

    private LogWord Screen() => this.ShortSide switch
    {
        < PhoneUpTo => Phone,
        < TabletUpTo => Tablet,
        _ => Desktop,
    };

    private LogWord FirstIn((string InTheAgent, LogWord Word)[] known) =>
        known.Where(candidate => this.Agent.Contains(candidate.InTheAgent, StringComparison.Ordinal)).Select(candidate => candidate.Word).FirstOrDefault(LogWord.Unknown);
}
