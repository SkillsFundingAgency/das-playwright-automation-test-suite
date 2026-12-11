using SFA.DAS.DfeAdmin.Service.Project.Helpers.DfeSign;
using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.Moderation;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_Moderation_Steps
{
    private readonly ScenarioContext _context;
    private readonly Moderation_HomePage _moderation_HomePage;
    private readonly Moderation_ProviderDetailsPage _moderation_ProviderDetailsPage;
    private readonly Moderation_UpdateProviderPage _moderation_UpdateProviderPage;
    private readonly Moderation_SearchPage _moderation_SearchPage;
    private readonly Moderation_CheckProviderUpdatePage _moderation_CheckProviderUpdatePage;

    public MS_Moderation_Steps(ScenarioContext context)
    {
        _context = context;
        _moderation_ProviderDetailsPage = new Moderation_ProviderDetailsPage(context);
        _moderation_UpdateProviderPage = new Moderation_UpdateProviderPage(context);
        _moderation_HomePage = new Moderation_HomePage(context);
        _moderation_SearchPage = new Moderation_SearchPage(context);
        _moderation_CheckProviderUpdatePage = new Moderation_CheckProviderUpdatePage(context);
    }

    [Given(@"^the tribal user searches for provider with UKPRN$")]
    public async Task GivenTheTribalUserSearchesForProviderWithUKPRN()
    {
        await new DfeAdminLoginStepsHelper(_context).NavigateAndLoginToASAdmin();

        await _moderation_HomePage.SearchForTrainingProvider();

        await _moderation_SearchPage.SearchTrainingProviderByUkprn(MS_DataHelper.UKPRN);
    }

    [When(@"^the tribal user chooses to change the provider details$")]
    public async Task WhenTheTribalUserChoosesToChangeTheProviderDetails()
    {
        await _moderation_ProviderDetailsPage.ChangeProviderDetail();
    }

    [Then(@"^the tribal user is allowed to make the change$")]
    public async Task ThenTheTribalUserIsAllowedToMakeTheChange()
    {
        await _moderation_UpdateProviderPage.EnterUpdateDescriptionAndContinue();

        await _moderation_CheckProviderUpdatePage.ContinueOnCheckProviderUpdatePage();

        await _moderation_ProviderDetailsPage.ChangeProviderDetail();
        
        await _moderation_UpdateProviderPage.VerifyUpdateDescriptionText();
        
    }

}
