using Microsoft.AspNetCore.Components;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public sealed record NoteEditorPlace(ElementReference Host, ElementReference Reader, NodeKey Item, NoteEditorTexts Texts);
