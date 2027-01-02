using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

public abstract record ChosenExport
{
    private protected ChosenExport()
    {
    }

    public static ChosenExport None { get; } = new Nothing();

    internal ChosenExport After(IAppEvent appEvent) => appEvent switch
    {
        ExportOpened opened => new Open(opened.Item, opened.LastFormat, opened.Warning),
        SheetClosed closed when closed.Sheet == ExportOpened.NameOfTheSheet => None,
        _ => this.Changed(appEvent),
    };

    internal abstract TResult Match<TResult>(Func<TResult> none, Func<Open, TResult> open);

    private protected abstract ChosenExport Changed(IAppEvent appEvent);

    internal sealed record Open(ItemId Item, FormatChoice? LastFormat, ExportWarning Warning) : ChosenExport
    {
        public FormatChoice Format { get; private init; } = LastFormat ?? FormatChoice.Markdown;

        public ExportWarning Warning { get; private init; } = Warning;

        public bool MayExport() => this.Warning switch
        {
            ExportWarning.FullUnread => false,
            ExportWarning.FullRead or ExportWarning.Brief or ExportWarning.BriefExplained => true,
        };

        internal override TResult Match<TResult>(Func<TResult> none, Func<Open, TResult> open) => open(this);

        private protected override ChosenExport Changed(IAppEvent appEvent) => appEvent switch
        {
            FormatChosen chosen => this with { Format = chosen.Format },
            WarningTicked => this with { Warning = Ticked(this.Warning) },
            WarningExplained => this with { Warning = Explained(this.Warning) },
            _ => this,
        };

        private static ExportWarning Ticked(ExportWarning warning) => warning switch
        {
            ExportWarning.FullUnread => ExportWarning.FullRead,
            ExportWarning.FullRead => ExportWarning.FullUnread,
            ExportWarning.Brief => ExportWarning.Brief,
            ExportWarning.BriefExplained => ExportWarning.BriefExplained,
        };

        private static ExportWarning Explained(ExportWarning warning) => warning switch
        {
            ExportWarning.Brief or ExportWarning.BriefExplained => ExportWarning.BriefExplained,
            ExportWarning.FullUnread => ExportWarning.FullUnread,
            ExportWarning.FullRead => ExportWarning.FullRead,
        };
    }

    private sealed record Nothing : ChosenExport
    {
        internal override TResult Match<TResult>(Func<TResult> none, Func<Open, TResult> open) => none();

        private protected override ChosenExport Changed(IAppEvent appEvent) => this;
    }
}
