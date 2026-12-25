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

    public async Task<ChosenFile> ChooseAsync(Action<ByteCount> chosen)
    {
        var file = await this.AnswerAsync();
        if (file.Accept(new Sizes()) is { } size)
        {
            chosen(size);
        }

        return file;
    }

    private Task<ChosenFile> AnswerAsync()
    {
        if (!this.isHeld)
        {
            return Task.FromResult(this.next);
        }

        var picker = new TaskCompletionSource<ChosenFile>();
        this.open.Enqueue(picker);
        return picker.Task;
    }

    private sealed class Sizes : IChosenFileVisitor<ByteCount?>
    {
        public ByteCount? VisitHanded(ChosenFileName name, ReadOnlyMemory<byte> content) => new ByteCount(content.Length);

        public ByteCount? VisitClosed() => null;

        public ByteCount? VisitTooLarge(ChosenFileName name, ByteCount size) => size;

        public ByteCount? VisitNotHandedOver(ChosenFileName name) => new ByteCount(0);
    }
}
