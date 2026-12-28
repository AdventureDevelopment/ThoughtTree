using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.General;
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

    public const string AppLog = nameof(AppLog);

    public const string ItemMenu = nameof(ItemMenu);

    public const string Focus = nameof(Focus);

    public const string OpenLink = nameof(OpenLink);

    public const string Export = nameof(Export);

    public const string Import = nameof(Import);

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

    public const string PictureAt = nameof(PictureAt);

    public const string Picture = nameof(Picture);

    public static string CapturedKeyOf(ItemCount captured) => captured.OneOrMany(CapturedOne, CapturedMany);

    public static TitleText InboxTitle(IStringLocalizer<OutlineTexts> texts) => new(texts[Inbox].Value);
}
