using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.Export;

public sealed class ExportTexts
{
    public const string MenuEntry = nameof(MenuEntry);

    public const string ExportOne = nameof(ExportOne);

    public const string ExportMany = nameof(ExportMany);

    public const string Format = nameof(Format);

    public const string Markdown = nameof(Markdown);

    public const string MarkdownDetail = nameof(MarkdownDetail);

    public const string Opml = nameof(Opml);

    public const string OpmlDetail = nameof(OpmlDetail);

    public const string AsLastTime = nameof(AsLastTime);

    public const string NotEncrypted = nameof(NotEncrypted);

    public const string FullWarning = nameof(FullWarning);

    public const string Understood = nameof(Understood);

    public const string BriefWarning = nameof(BriefWarning);

    public const string WhatThisMeans = nameof(WhatThisMeans);

    public const string ExportUnencrypted = nameof(ExportUnencrypted);

    public const string ExportedOne = nameof(ExportedOne);

    public const string ExportedMany = nameof(ExportedMany);

    public const string NotSaved = nameof(NotSaved);

    public static string TitleKeyOf(ItemCount items) => items.OneOrMany(ExportOne, ExportMany);

    public static string ExportedKeyOf(ItemCount items) => items.OneOrMany(ExportedOne, ExportedMany);
}
