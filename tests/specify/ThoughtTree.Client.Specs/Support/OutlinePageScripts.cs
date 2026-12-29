using System.Reflection;
using System.Text.Json;
using ThoughtTree.Client.SpecHost;

namespace ThoughtTree.Client.Specs.Support;

internal static class OutlinePageScripts
{
    private const string ScriptExtension = ".js";

    private const string Namespace = "window.outlinePage";

    private static readonly JsonSerializerOptions WebNames = new(JsonSerializerDefaults.Web);

    public static string ShownLines { get; } = Call(nameof(ShownLines));

    public static string EditedLine { get; } = Call(nameof(EditedLine));

    public static string LineOfTitle { get; } = Call(nameof(LineOfTitle));

    public static string MarkedAsSelected { get; } = Call(nameof(MarkedAsSelected));

    public static string MarksOfLine { get; } = Call(nameof(MarksOfLine));

    public static string LinesOfTitle { get; } = Call(nameof(LinesOfTitle));

    public static string LinesOf { get; } = Call(nameof(LinesOf));

    public static string ElementsInside { get; } = Call(nameof(ElementsInside));

    public static string WatchTheNoteToolbar { get; } = Call(nameof(WatchTheNoteToolbar));

    public static string NoteToolbarShownAtTheTop { get; } = Call(nameof(NoteToolbarShownAtTheTop));

    public static string PartsOfNodeWithNote { get; } = Call(nameof(PartsOfNodeWithNote));

    public static string TitlesWithLineBreak { get; } = Call(nameof(TitlesWithLineBreak));

    public static string ClippedTitles { get; } = Call(nameof(ClippedTitles));

    public static string TitlesDirectlyUnder { get; } = Call(nameof(TitlesDirectlyUnder));

    public static string SlotsOfBar { get; } = Call(nameof(SlotsOfBar));

    public static string EndButtonOfBar { get; } = Call(nameof(EndButtonOfBar));

    public static string SidewaysOverflow { get; } = Call(nameof(SidewaysOverflow));

    public static string HeightOfBar { get; } = Call(nameof(HeightOfBar));

    public static string IconOfEndButton { get; } = Call(nameof(IconOfEndButton));

    public static string IconsOfBar { get; } = Call(nameof(IconsOfBar));

    public static string StemOfText { get; } = Call(nameof(StemOfText));

    public static string IconColoursOfBar { get; } = Call(nameof(IconColoursOfBar));

    public static string LabelInItsBar { get; } = Call(nameof(LabelInItsBar));

    public static string ControlsThatTakeTheKeyboardOutside { get; } = Call(nameof(ControlsThatTakeTheKeyboardOutside));

    public static string HoldsFocus { get; } = Call(nameof(HoldsFocus));

    public static string NoteText { get; } = Call(nameof(NoteText));

    public static string ActivateLikeAScreenReader { get; } = Call(nameof(ActivateLikeAScreenReader));

    public static string WrittenLines { get; } = Call(nameof(WrittenLines));

    public static string ToolbarPlacement { get; } = Call(nameof(ToolbarPlacement));

    public static string FocusColumn { get; } = Call(nameof(FocusColumn));

    public static string ButtonsUnderCaptureButton { get; } = Call(nameof(ButtonsUnderCaptureButton));

    public static string OnScreenKeyboardPlaced { get; } = Call(nameof(OnScreenKeyboardPlaced));

    public static string PastTheKeyboardSettleTime { get; } = Call(nameof(PastTheKeyboardSettleTime));

    public static string ReaderTakesTouchOn { get; } = Call(nameof(ReaderTakesTouchOn));

    public static string ShowPageAs { get; } = Call(nameof(ShowPageAs));

    public static string ReadNoteStructure { get; } = Call(nameof(ReadNoteStructure));

    public static string ReadNoteParts { get; } = Call(nameof(ReadNoteParts));

    public static string RecordPolicyViolations { get; } = Call(nameof(RecordPolicyViolations));

    public static string PageStyles { get; } = Call(nameof(PageStyles));

    public static string ReadAndWrittenStructure { get; } = Call(nameof(ReadAndWrittenStructure));

    public static string MoreMenuLook { get; } = Call(nameof(MoreMenuLook));

    public static string MoreButtonLook { get; } = Call(nameof(MoreButtonLook));

    public static string AnimationName { get; } = Call(nameof(AnimationName));

    public static string MenuEntryBoxes { get; } = Call(nameof(MenuEntryBoxes));

    public static string FontsLoaded { get; } = Call(nameof(FontsLoaded));

    public static string TextsInAnotherFont { get; } = Call(nameof(TextsInAnotherFont));

    public static string FontIsLoaded { get; } = Call(nameof(FontIsLoaded));

    public static string FontFiles { get; } = Call(nameof(FontFiles));

    public static string WriteClipboard { get; } = Call(nameof(WriteClipboard));

    public static string ReadClipboard { get; } = Call(nameof(ReadClipboard));

    public static string RefuseTheClipboard { get; } = Call(nameof(RefuseTheClipboard));

    public static string AppLogIsStored { get; } = Call(nameof(AppLogIsStored));

    public static string RefuseTheStorage { get; } = Call(nameof(RefuseTheStorage));

    public static string RefuseToSaveFiles { get; } = Call(nameof(RefuseToSaveFiles));

    public static string IsSelectedWhole { get; } = Call(nameof(IsSelectedWhole));

    public static string LetScrollingEnd { get; } = Call(nameof(LetScrollingEnd));

    public static string ScrollToTheEnd { get; } = Call(nameof(ScrollToTheEnd));

    public static string ScrollOffset { get; } = Call(nameof(ScrollOffset));

    public static string ShowsFocusRing { get; } = Call(nameof(ShowsFocusRing));

    public static string InsideCountPlace { get; } = Call(nameof(InsideCountPlace));

    public static string ChildMarkUnderParentTitle { get; } = Call(nameof(ChildMarkUnderParentTitle));

    public static string StartsOfFocus { get; } = Call(nameof(StartsOfFocus));

    public static string PartAndFirstLine { get; } = Call(nameof(PartAndFirstLine));

    public static string MarkColumn { get; } = Call(nameof(MarkColumn));

    public static string MarkColours { get; } = Call(nameof(MarkColours));

    public static string AfterNextFrame { get; } = Call(nameof(AfterNextFrame));

    public static string LookOfDragRow { get; } = Call(nameof(LookOfDragRow));

    public static string PointsOfRow { get; } = Call(nameof(PointsOfRow));

    public static string CancelsTheLongPress { get; } = Call(nameof(CancelsTheLongPress));

    public static string TakesTheFingerForScrolling { get; } = Call(nameof(TakesTheFingerForScrolling));

    public static string PullsToRefresh { get; } = Call(nameof(PullsToRefresh));

    public static string PageClockNow { get; } = Call(nameof(PageClockNow));

    public static string WatchTheDrag { get; } = Call(nameof(WatchTheDrag));

    public static string RecentDragEvents { get; } = Call(nameof(RecentDragEvents));

    public static string StartAgainWith { get; } = Call(nameof(StartAgainWith));

    public static string AdvanceTime { get; } = Call(nameof(AdvanceTime));

    public static string LetTimePassWithEachLook { get; } = Call(nameof(LetTimePassWithEachLook));

    public static string TimeNow { get; } = Call(nameof(TimeNow));

    public static string SetupOf(double subPixel, PageSettings settings)
    {
        var pageSettings = JsonSerializer.Serialize(new
        {
            subPixel,
            rootStyles = settings.RootStyles,
            rootTokens = settings.RootTokens,
            stillTokens = Tokens.Motion,
            specHost = typeof(SpecHooks).Assembly.GetName().Name,
        });
        var calls = typeof(OutlinePageScripts).GetProperties(BindingFlags.Public | BindingFlags.Static).Select(script => JavaScriptName(script.Name));
        return $"const pageSettings = {pageSettings};\n{string.Join('\n', ScriptFiles())}\n{Namespace} = {{ {string.Join(", ", calls)} }};";
    }

    public static string LoadedStateOf(string? tree) => $"window.specHostState = {JsonSerializer.Serialize(new LoadedState(tree), WebNames)};";

    private static string Call(string name) => $"(...values) => {Namespace}.{JavaScriptName(name)}(...values)";

    private static string JavaScriptName(string name) => $"{char.ToLowerInvariant(name[0])}{name[1..]}";

    private static IEnumerable<string> ScriptFiles()
    {
        var assembly = typeof(OutlinePageScripts).Assembly;
        foreach (var resource in assembly.GetManifestResourceNames().Where(name => name.EndsWith(ScriptExtension, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
            yield return reader.ReadToEnd();
        }
    }
}
