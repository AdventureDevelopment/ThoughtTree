namespace ThoughtTree.Client.App.Import;

public interface IChosenFiles
{
    public Task<ChosenFile> ChooseAsync();
}
