using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.Tests;

/// What the scenarios need to see and do, in the words of one variant.
public interface IVariant
{
    IReadOnlyList<Row> Outline { get; }

    /// None: the sheet is closed.
    IReadOnlyList<Row>? Capture { get; }

    /// None: nothing is focused.
    string? Heading { get; }

    Line? InOutline { get; }

    Line? InCapture { get; }

    Line? InHeading { get; }

    object Rename(ItemId item);

    object NewLineBelow(ItemId item);

    object Focus(ItemId item);

    object RenameHeading();

    object OpenCapture();
}
