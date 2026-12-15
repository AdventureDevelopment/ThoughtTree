using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class OutlineTexts
{
    public const string Outline = nameof(Outline);

    public const string AddHere = nameof(AddHere);

    public const string Title = nameof(Title);

    public const string Untitled = nameof(Untitled);

    public const string EditingToolbar = nameof(EditingToolbar);

    public const string Outdent = nameof(Outdent);

    public const string Indent = nameof(Indent);

    public const string MoveUp = nameof(MoveUp);

    public const string MoveDown = nameof(MoveDown);

    public const string Done = nameof(Done);

    public const string Expand = nameof(Expand);

    public const string Collapse = nameof(Collapse);

    public const string More = nameof(More);

    public const string CollapseAll = nameof(CollapseAll);

    public const string ExpandAll = nameof(ExpandAll);

    public const string ItemMenu = nameof(ItemMenu);

    public const string Focus = nameof(Focus);

    public const string Back = nameof(Back);

    public const string Note = nameof(Note);

    public const string WriteANote = nameof(WriteANote);

    public const string NoteToolbar = nameof(NoteToolbar);

    public const string HeadingsInPaste = nameof(HeadingsInPaste);

    public const string HeadingsBecomeThoughts = nameof(HeadingsBecomeThoughts);

    public const string TurnHeadingsIntoThoughts = nameof(TurnHeadingsIntoThoughts);

    public const string KeepAsOneNote = nameof(KeepAsOneNote);

    public const string Inbox = nameof(Inbox);

    public const string Capture = nameof(Capture);

    public const string CloseCapture = nameof(CloseCapture);

    public const string CaptureTarget = nameof(CaptureTarget);

    public const string CapturedOne = nameof(CapturedOne);

    public const string CapturedMany = nameof(CapturedMany);

    public const string MovedTo = nameof(MovedTo);

    public const string UndoTyping = nameof(UndoTyping);

    public const string RedoTyping = nameof(RedoTyping);

    public const string Bold = nameof(Bold);

    public const string Italic = nameof(Italic);

    public const string Strikethrough = nameof(Strikethrough);

    public const string Code = nameof(Code);

    public const string Heading = nameof(Heading);

    public const string BulletedList = nameof(BulletedList);

    public const string NumberedList = nameof(NumberedList);

    public const string Quote = nameof(Quote);

    public const string OutdentListLine = nameof(OutdentListLine);

    public const string IndentListLine = nameof(IndentListLine);

    public const string Table = nameof(Table);

    public const string WebLink = nameof(WebLink);

    public const string Divider = nameof(Divider);

    public const string MoreFormatting = nameof(MoreFormatting);

    public const string PictureAt = nameof(PictureAt);

    public const string Picture = nameof(Picture);

    public static string CapturedKeyOf(ItemCount captured) => captured.Value == 1 ? CapturedOne : CapturedMany;

    public static TitleText InboxTitle(IStringLocalizer<OutlineTexts> texts) => new(texts[Inbox].Value);

    public static string KeyOf(FormattingCommand command) => command switch
    {
        FormattingCommand.Undo => UndoTyping,
        FormattingCommand.Redo => RedoTyping,
        FormattingCommand.Bold => Bold,
        FormattingCommand.Italic => Italic,
        FormattingCommand.Strikethrough => Strikethrough,
        FormattingCommand.Code => Code,
        FormattingCommand.Heading => Heading,
        FormattingCommand.BulletList => BulletedList,
        FormattingCommand.NumberedList => NumberedList,
        FormattingCommand.Quote => Quote,
        FormattingCommand.Outdent => OutdentListLine,
        FormattingCommand.Indent => IndentListLine,
        FormattingCommand.Table => Table,
        FormattingCommand.WebLink => WebLink,
        FormattingCommand.Divider => Divider,
    };
}
