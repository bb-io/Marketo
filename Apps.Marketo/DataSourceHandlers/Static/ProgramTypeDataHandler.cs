using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Marketo.DataSourceHandlers.Static;

public class ProgramTypeDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData()
    {
        return
        [
            new DataSourceItem("Default", "Default"),
            new DataSourceItem("Event", "Event"),
            new DataSourceItem("Event with Webinar", "Event with Webinar"),
            new DataSourceItem("Engagement", "Engagement"),
            new DataSourceItem("Email", "Email"),
        ];
    }
}