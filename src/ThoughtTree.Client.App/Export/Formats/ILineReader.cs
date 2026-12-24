namespace ThoughtTree.Client.App.Export.Formats;

internal interface ILineReader
{
    public int ItemsSoFar { get; }

    public void ReadLine(string line);

    public ReadDocument Document();
}
