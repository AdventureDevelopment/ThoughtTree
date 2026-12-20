using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed class NoteToolbarTexts
{
    public const string UndoTyping = nameof(UndoTyping);

    public const string RedoTyping = nameof(RedoTyping);

    public const string Bold = nameof(Bold);

    public const string Italic = nameof(Italic);

    public const string Strikethrough = nameof(Strikethrough);

    public const string Code = nameof(Code);

    public const string Heading = nameof(Heading);

    public const string BulletList = nameof(BulletList);

    public const string NumberedList = nameof(NumberedList);

    public const string Quote = nameof(Quote);

    public const string OutdentListLine = nameof(OutdentListLine);

    public const string IndentListLine = nameof(IndentListLine);

    public const string Table = nameof(Table);

    public const string WebLink = nameof(WebLink);

    public const string Divider = nameof(Divider);

    public const string MoreFormatting = nameof(MoreFormatting);

    public static string KeyOf(FormattingCommand command) => command switch
    {
        FormattingCommand.Undo => UndoTyping,
        FormattingCommand.Redo => RedoTyping,
        FormattingCommand.Bold => Bold,
        FormattingCommand.Italic => Italic,
        FormattingCommand.Strikethrough => Strikethrough,
        FormattingCommand.Code => Code,
        FormattingCommand.Heading => Heading,
        FormattingCommand.BulletList => BulletList,
        FormattingCommand.NumberedList => NumberedList,
        FormattingCommand.Quote => Quote,
        FormattingCommand.Outdent => OutdentListLine,
        FormattingCommand.Indent => IndentListLine,
        FormattingCommand.Table => Table,
        FormattingCommand.WebLink => WebLink,
        FormattingCommand.Divider => Divider,
    };
}
