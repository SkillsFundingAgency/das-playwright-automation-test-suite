using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages;
using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;
using SFA.DAS.ProviderLogin.Service.Project.Helpers;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_YourDetails_Steps
{
    private readonly ScenarioContext _context;
    private readonly ManagingStandardsProviderHomePage _managingStandardsProviderHomePage;
    private readonly YourStandardsAndTrainingVenuesPage _yourStandardsAndTrainingVenuesPage;
    private readonly TrainingVenuesPage _trainingVenuesPage;
    private readonly ManageTheStandardsYouDeliverPage _manageTheStandardsYouDeliverPage;
    private readonly TrainingProviderOverviewPage _trainingProviderOverviewPage;
    private readonly ManageAStandard_TeacherPage _manageAStandard_TeacherPage;
    private readonly YourContactInformationForThisStandardPage _yourContactInformationForThisStandardPage;
    private readonly RegulatedStandardPage _regulatedStandardPage;
    private readonly YouMustBeApprovePage _youMustBeApprovePage;
    private readonly WhereWillThisStandardBeDeliveredPage _whereWillThisStandardBeDeliveredPage;
    private readonly TrainingLocation_ConfirmVenuePage _trainingLocation_ConfirmVenuePage;
    private readonly VenueAndDeliveryPage _venueAndDeliveryPage;
    private readonly AnyWhereInEnglandPage _anyWhereInEnglandPage;
    private readonly WhereCanYouDeliverTrainingPage _whereCanYouDeliverTrainingPage;

    public MS_YourDetails_Steps(ScenarioContext context)
    {
        _context = context;
        _managingStandardsProviderHomePage = new ManagingStandardsProviderHomePage(_context);
        _yourStandardsAndTrainingVenuesPage = new YourStandardsAndTrainingVenuesPage(_context);
        _trainingVenuesPage = new TrainingVenuesPage(_context);
        _manageTheStandardsYouDeliverPage = new ManageTheStandardsYouDeliverPage(_context);
        _trainingProviderOverviewPage = new TrainingProviderOverviewPage(_context);
        _manageAStandard_TeacherPage = new ManageAStandard_TeacherPage(_context);
        _yourContactInformationForThisStandardPage = new YourContactInformationForThisStandardPage(_context);
        _regulatedStandardPage = new RegulatedStandardPage(_context);
        _youMustBeApprovePage = new YouMustBeApprovePage(_context);
        _whereWillThisStandardBeDeliveredPage = new WhereWillThisStandardBeDeliveredPage(_context);
        _trainingLocation_ConfirmVenuePage = new TrainingLocation_ConfirmVenuePage(_context);
        _venueAndDeliveryPage = new VenueAndDeliveryPage(_context);
        _anyWhereInEnglandPage = new AnyWhereInEnglandPage(_context);
        _whereCanYouDeliverTrainingPage = new WhereCanYouDeliverTrainingPage(_context);
    }

    [Given(@"^the provider logs into portal$")]
    public async Task GivenTheProviderLogsIntoPortal() => await new ProviderHomePageStepsHelper(_context).GoToProviderHomePage(false);

    [Then(@"^the provider verifies organisation details$")]
    public async Task ThenTheProviderVerifiesOrganisationDetails()
    {
        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessTrainingLocations();

        await _trainingVenuesPage.NavigateBackToReviewYourDetails();

        //var page4 = await page3.AccessTrainingTypesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();
    }

    [Then(@"^the provider verifies provider overview$")]
    public async Task ThenTheProviderVerifiesProviderOverview()
    {

        await _manageTheStandardsYouDeliverPage.ReturnToYourStandardsAndTrainingVenues();

        await _yourStandardsAndTrainingVenuesPage.AccessProviderOverview();

        await _trainingProviderOverviewPage.NavigateBackToReviewYourDetails();

       // var page5 = await page4.AccessTrainingTypesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();
    }

    [Then(@"^the provider updates contact details$")]
    public async Task ThenTheProviderUpdatesContactDetails()
    {
        await _manageTheStandardsYouDeliverPage.AccessTeacher();

        await _manageAStandard_TeacherPage.UpdateTheseContactDetails();

        await _yourContactInformationForThisStandardPage.UpdateContactInformation();
    }

    [When(@"^the provider is able to approve regulated standard$")]
    public async Task WhenTheProviderIsAbleToApproveRegulatedStandard()
    {
        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();

        await _manageTheStandardsYouDeliverPage.AccessTeacher();

        await _manageAStandard_TeacherPage.AccessApprovedByRegulationOrNot();

        await _regulatedStandardPage.ApproveStandard_FromStandardsPage();

    }

    [Then(@"^the provider is able to disapprove regulated standard$")]
    public async Task ThenTheProviderIsAbleToDisapproveRegulatedStandard()
    {
        await _manageAStandard_TeacherPage.AccessApprovedByRegulationOrNot();

        await _regulatedStandardPage.DisApproveStandard();

        await _youMustBeApprovePage.ContinueToTeacher_ManageStandardPage();

        await _manageAStandard_TeacherPage.Return_StandardsManagement();

    }

    [When(@"^the provider is able to change the standard delivered in one of the training locations$")]
    public async Task WhenTheProviderIsAbleToChangeTheStandardDeliveredInOneOfTheTrainingLocations()
    {
        await _manageAStandard_TeacherPage.AccessWhereYouWillDeliverThisStandard();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtOneofYourTrainingLocations();

        await _trainingLocation_ConfirmVenuePage.ConfirmVenueDetailsAndDeliveryMethod_AtOneOFYourTrainingLocation();
    }

    [When(@"^the provider is able to add the training locations$")]
    public async Task WhenTheProviderIsAbleToAddTheTrainingLocations()
    {
        await _manageAStandard_TeacherPage.AccessEditTrainingLocations();

        await _trainingVenuesPage.AccessSeeTrainingVenue();

        await _venueAndDeliveryPage.ChooseTheVenueDeliveryAndContinue();

        await _trainingVenuesPage.NavigateBackToStandardPage();
    }

    [When(@"^the provider is able to change the standard delivered at an employers location national provider$")]
    public async Task WhenTheProviderIsAbleToChangeTheStandardDeliveredAtAnEmployersLocationNationalProvider()
    {

        await _manageAStandard_TeacherPage.AccessWhereYouWillDeliverThisStandard();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtAnEmployersLocation_ManageStandard();

        await _anyWhereInEnglandPage.YesDeliverAnyWhereInEngland_ManageStandard();
    }

    [When(@"^the provider is able to change the standard delivered in both not a national provider$")]
    public async Task WhenTheProviderIsAbleToChangeTheStandardDeliveredInBothNotANationalProvider()
    {
        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();

        await _manageTheStandardsYouDeliverPage.AccessTeacher();

        await _manageAStandard_TeacherPage.AccessWhereYouWillDeliverThisStandard();

        await _whereWillThisStandardBeDeliveredPage.ConfirmStandardWillDeliveredInBoth();

        await _trainingLocation_ConfirmVenuePage.ConfirmVenueDetailsAndDeliveryMethod_AtBoth();

        await _anyWhereInEnglandPage.NoDeliverAnyWhereInEngland();

        await _whereCanYouDeliverTrainingPage.SelectDerbyRutlandRegionsAndConfirm();
    }

    [When(@"^the provider is able to edit the regions$")]
    public async Task WhenTheProviderIsAbleToEditTheRegions()
    {
        await _manageAStandard_TeacherPage.AccessWhereYouWillDeliverThisStandard();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtAnEmployersLocation_ManageStandard();

        await _anyWhereInEnglandPage.NoDeliverAnyWhereInEngland();

        await _whereCanYouDeliverTrainingPage.SelectDerbyRutlandRegionsAndConfirm();

        await _manageAStandard_TeacherPage.AccessEditTheseRegions();

        await _whereCanYouDeliverTrainingPage.EditRegionsAddLutonEssexAndConfirm();
    }
}
