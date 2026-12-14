using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed class DragReportEventArgs : EventArgs
{
    public DragReport Report { get; set; }

    public string Key { get; set; } = "";

    private NodeKey Row => new(this.Key);

    public void ApplyTo(IDragTarget target)
    {
        Action report = this.Report switch
        {
            DragReport.Lift => () => target.Lift(this.Row),
            DragReport.HoverTop => () => target.Hover(DragPosition.OverTopOf(this.Row)),
            DragReport.HoverMiddle => () => target.Hover(DragPosition.OverMiddleOf(this.Row)),
            DragReport.HoverBottom => () => target.Hover(DragPosition.OverBottomOf(this.Row)),
            DragReport.HoverOutside => () => target.Hover(DragPosition.Outside),
            DragReport.Rest => () => target.Rest(this.Row),
            DragReport.Drop => target.Drop,
            DragReport.Cancel => target.Cancel,
        };
        report();
    }
}
