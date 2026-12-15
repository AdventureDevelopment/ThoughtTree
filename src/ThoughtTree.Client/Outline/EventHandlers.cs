using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.Focus;

namespace ThoughtTree.Client.Outline;

[EventHandler("ondragreport", typeof(DragReportEventArgs))]
[EventHandler("onnoteedit", typeof(NoteEditEventArgs))]
[EventHandler("onnotecommand", typeof(NoteCommandEventArgs))]
public static class EventHandlers
{
}
