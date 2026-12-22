using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeChosenFiles : IChosenFiles
{
    private readonly Queue<TaskCompletionSource<ChosenFile>> open = new();
    private ChosenFile next = ChosenFile.Closed;
    private bool isHeld;

    public void Offer(ChosenFile file) => this.next = file;

    public void HoldThePicker() => this.isHeld = true;

    public void AnswerTheFirstPicker(ChosenFile file) => this.open.Dequeue().SetResult(file);

    public Task<ChosenFile> ChooseAsync()
    {
        if (!this.isHeld)
        {
            return Task.FromResult(this.next);
        }

        var picker = new TaskCompletionSource<ChosenFile>();
        this.open.Enqueue(picker);
        return picker.Task;
    }
}
