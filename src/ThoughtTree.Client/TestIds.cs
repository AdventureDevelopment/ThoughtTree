using System.Reflection;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client;

public static class TestIds
{
    public const string BottomBar = "bottom-bar";

    public const string Screen = "screen";

    public const string EditingToolbar = "editing-toolbar";

    public const string BarIcon = "bar-icon";

    public const string BarLabel = "bar-label";

    public const string TreeName = "tree-name";

    public const string Outline = "outline";

    public const string Item = "item";

    public const string Node = "node";

    public const string ItemTitle = "item-title";

    public const string MarkArrow = "mark-arrow";

    public const string MarkDot = "mark-dot";

    public const string Mark = "mark";

    public const string InsideCount = "inside-count";

    public const string More = "more";

    public const string MoreMenu = "more-menu";

    public const string ItemMenuButton = "item-menu-button";

    public const string ItemMenu = "item-menu";

    public const string OpenLink = "open-link";

    public const string FocusPage = "focus-page";

    public const string Back = "back";

    public const string FocusTitle = "focus-title";

    public const string FocusTitleReader = "focus-title-reader";

    public const string FocusTitleField = "focus-title-field";

    public const string Note = "note";

    public const string NodeNote = "node-note";

    public const string Branch = "branch";

    public const string NoteToolbar = "note-toolbar";

    public const string NoteReader = "note-reader";

    public const string FocusContent = "focus-content";

    public const string MoreFormatting = "more-formatting";

    public const string PicturePlaceholder = "picture-placeholder";

    public const string PasteSheet = "paste-sheet";

    public const string CaptureButton = "capture-button";

    public const string CaptureSheet = "capture-sheet";

    public const string CaptureTarget = "capture-target";

    public const string CaptureClose = "capture-close";

    public const string CapturedLine = "captured-line";

    public const string CaptureToolbar = "capture-toolbar";

    public const string ImportSheet = "import-sheet";

    public const string ImportBand = "import-band";

    public const string Message = "message";

    public const string AddHere = "add-here";

    public const string AppLogSheet = "app-log-sheet";

    public const string AppLogText = "app-log-text";

    public const string Backdrop = "sheet-backdrop";

    public const string CancelImport = "import-cancel";

    public const string CollapseAll = "collapse-all";

    public const string ExpandAll = "expand-all";

    public const string MenuBackdrop = "menu-backdrop";

    public const string OpenAppLog = "open-app-log";

    public const string OpenFocus = "open-focus";

    public const string OpenImport = "open-import";

    public const string SheetAnswer = "sheet-answer";

    public const string SheetClose = "sheet-close";

    public const string SheetLink = "sheet-link";

    public const string SheetOption = "sheet-option";

    public const string SheetOtherAnswer = "sheet-other-answer";

    public const string ToolDone = "tool-done";

    public const string ToolIndent = "tool-indent";

    public const string ToolMoveDown = "tool-move-down";

    public const string ToolMoveUp = "tool-move-up";

    public const string ToolOutdent = "tool-outdent";

    public static IEnumerable<string> All() =>
        typeof(TestIds).GetFields(BindingFlags.Public | BindingFlags.Static).Select(testId => (string)testId.GetRawConstantValue()!).Concat(Enum.GetValues<FormattingCommand>().Select(NoteTool))
            .Concat(Features.All.OfType<IHaveTestIds>().SelectMany(feature => feature.TestIds));

    public static string Of(SheetName sheet) => sheet.Text + "-sheet";

    public static string NoteTool(FormattingCommand command) => "note-tool-" + command.ToString().ToLowerInvariant();
}
