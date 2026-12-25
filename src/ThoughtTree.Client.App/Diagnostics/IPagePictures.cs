namespace ThoughtTree.Client.App.Diagnostics;

public interface IPagePictures
{
    public Task<TimeSpan?> NextPictureAsync();

    public Task<FirstPicture?> TreeShownAsync();

    public LogSize? Memory();
}
