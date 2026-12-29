using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.Parts.Sheets;

public sealed class SheetsOverThePage : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Fills(PlaceName.OverThePage, typeof(SheetsView));
}
