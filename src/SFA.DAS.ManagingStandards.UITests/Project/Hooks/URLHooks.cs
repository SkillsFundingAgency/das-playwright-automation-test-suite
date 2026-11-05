using SFA.DAS.Framework.Hooks;
using System;
using System.Collections.Generic;
using System.Text;

namespace SFA.DAS.ManagingStandards.UITests.Project.Hooks;
public class Hooks(ScenarioContext context) : FrameworkBaseHooks(context)
{
    [BeforeScenario(Order = 30)]
    public async Task SetUpHelpers()
    {
        context.Set(new ManagingStandardsDataHelpers());

        var url = UrlConfig.Provider_BaseUrl;

        if (context.ScenarioInfo.Tags.Contains("managingstandards08"))
        {
            url = UrlConfig.Admin_BaseUrl;
        }

        await Navigate(url);
    }
}
