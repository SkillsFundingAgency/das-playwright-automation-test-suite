using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_AddAndDelete_Steps
{
    private string StandardName;
    private readonly ScenarioContext _context;
    private readonly ManageTheStandardsYouDeliverPage _manageTheStandardsYouDeliverPage;
    private readonly ManagingStandardsProviderHomePage _managingStandardsProviderHomePage;
    private readonly ManageAStandardPage _manageAStandardPage;
    private readonly ManageYourAppUnitPage _manageYourAppUnitPage;
    private readonly ManageAnAppUnitPage _manageAnAppUnitPage;
    private readonly YourStandardsAndTrainingVenuesPage _yourStandardsAndTrainingVenuesPage;
    private readonly AddAStandardPage _addAStandardPage;
    private readonly SelectAStandardPage _selectAStandardPage;
    private readonly UseYourSavedContactDetailsPage _useYourSavedContactDetailsPage;
    private readonly YourContactInformationForThisStandardPage _yourContactInformationForThisStandardPage;
    private readonly WhereWillThisStandardBeDeliveredPage _whereWillThisStandardBeDeliveredPage;
    private readonly TrainingVenuesPage _trainingVenuesPage;
    private readonly VenueAndDeliveryPage _venueAndDeliveryPage;
    private readonly AnyWhereInEnglandPage _anyWhereInEnglandPage;
    private readonly AreYouSureDeleteStandardPage _areYouSureDeleteStandardPage;
    private readonly YourContactInformationForThisAppUnit _yourContactInformationForThisAppUnitPage;
    private readonly WhereWillThisAppUnitBeDeliveredPage _whereWillThisAppUnitBeDeliveredPage;
    private readonly VenueAndDelivery_ApprenticeshipUnitPage _venueAndDelivery_ApprenticeshipUnitPage;
    private readonly AnyWhereInEngland_ApprenticeshipUnitPage _anyWhereInEngland_ApprenticeshipUnitPage;
    private readonly ApprenticeshipUnit_SavedPage _apprenticeshipUnit_SavedPage;
    private readonly AreYouSureDeleteAppUnitPage _areYouSureDeleteAppUnitPage;

    public MS_AddAndDelete_Steps(ScenarioContext context)
    {
        _context = context;
        _manageTheStandardsYouDeliverPage = new ManageTheStandardsYouDeliverPage(context);
        _managingStandardsProviderHomePage = new ManagingStandardsProviderHomePage(context);
        _manageAStandardPage = new ManageAStandardPage(context, StandardName);
        _yourStandardsAndTrainingVenuesPage = new YourStandardsAndTrainingVenuesPage(context);
        _addAStandardPage = new AddAStandardPage(context, StandardName);
        _selectAStandardPage = new SelectAStandardPage(context);
        _useYourSavedContactDetailsPage = new UseYourSavedContactDetailsPage(context);
        _yourContactInformationForThisStandardPage = new YourContactInformationForThisStandardPage(context);
        _whereWillThisStandardBeDeliveredPage = new WhereWillThisStandardBeDeliveredPage(context);
        _trainingVenuesPage = new TrainingVenuesPage(context);
        _venueAndDeliveryPage = new VenueAndDeliveryPage(context);
        _anyWhereInEnglandPage = new AnyWhereInEnglandPage(context);
        _manageYourAppUnitPage = new ManageYourAppUnitPage(context);
        _yourContactInformationForThisAppUnitPage = new YourContactInformationForThisAppUnit(context);
        _whereWillThisAppUnitBeDeliveredPage = new WhereWillThisAppUnitBeDeliveredPage(context);
        _venueAndDelivery_ApprenticeshipUnitPage = new VenueAndDelivery_ApprenticeshipUnitPage(context);
        _apprenticeshipUnit_SavedPage = new ApprenticeshipUnit_SavedPage(context);
        _anyWhereInEngland_ApprenticeshipUnitPage = new AnyWhereInEngland_ApprenticeshipUnitPage(context);
        _areYouSureDeleteAppUnitPage = new AreYouSureDeleteAppUnitPage(context);
        _areYouSureDeleteStandardPage = new AreYouSureDeleteStandardPage(context);
        _manageAnAppUnitPage = new ManageAnAppUnitPage(context, StandardName);
    }

    [When(@"^the provider is able to add the standard delivered in one of the training locations$")]
    public async Task WhenTheProviderIsAbleToAddTheStandardDeliveredInOneOfTheTrainingLocations()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Standard_ActuaryLevel7;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();

        await _manageTheStandardsYouDeliverPage.AccessAddStandard();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails();

        await _yourContactInformationForThisStandardPage.Add_ContactInformation();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtOneofYourTrainingLocations_AddStandard();

        await _trainingVenuesPage.AccessSeeANewTrainingVenue_AddStandard();

        await _venueAndDeliveryPage.ChooseTheVenueDeliveryAndContinue();

        await _trainingVenuesPage.Save_NewTrainingVenue_Continue(StandardName);

        await _addAStandardPage.Save_NewStandard_Continue();
    }

    [When("^the provider is able to add the standard using new contact details$")]
    public async Task WhenTheProviderIsAbleToAddTheStandardUsingNewContactDetails()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Standard_ActuaryLevel7;
       
        await _manageTheStandardsYouDeliverPage.AccessAddStandard();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue();

        await _useYourSavedContactDetailsPage.NoDontUseExistingContactDetails();

        await _yourContactInformationForThisStandardPage.AddNewContactInformation();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtOneofYourTrainingLocations_AddStandard();

        await _trainingVenuesPage.AccessSeeANewTrainingVenue_AddStandard();

        await _venueAndDeliveryPage.ChooseTheVenueDeliveryAndContinue();

        await _trainingVenuesPage.Save_NewTrainingVenue_Continue(StandardName);

        await _addAStandardPage.Save_NewStandard_Continue();
    }

    [When("^the provider is able to add the standard delivered nationally$")]
    public async Task WhenTheProviderIsAbleToAddTheStandardDeliveredNationally()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Standard_ActuaryLevel7;

        await _manageTheStandardsYouDeliverPage.AccessAddStandard();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue();

        await _useYourSavedContactDetailsPage.NoDontUseExistingContactDetails();

        await _yourContactInformationForThisStandardPage.AddNewContactInformation();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtAnEmployersLocation_AddStandard();

        await _anyWhereInEnglandPage.YesDeliverAnyWhereInEngland_AddStandard(StandardName);

        await _addAStandardPage.Save_NewStandard_Continue();
    }

    [When(@"^the provider is able to delete the standard$")]
    public async Task WhenTheProviderIsAbleToDeleteTheStandard()
    {
        await _manageTheStandardsYouDeliverPage.AccessActuaryLevel7(StandardName);

        await _manageAStandardPage.ClickDeleteAStandard();

        await _areYouSureDeleteStandardPage.DeleteStandard();
    }

    [When(@"^the provider is able to delete the ApprenticeshipUnit$")]
    public async Task WhenTheProviderIsAbleToDeleteTheApprenticeshipUnit()
    {
        await _manageTheStandardsYouDeliverPage.AccessActuaryLevel7(StandardName);

        await _manageAStandardPage.ClickDeleteAStandard();

        await _areYouSureDeleteStandardPage.DeleteStandard();
    }

    [When(@"^the provider is able to add the ApprenticeshipUnit delivered in one of the training locations$")]
    public async Task WhenTheProviderIsAbleToAddTheApprenticeshipUnitDeliveredInOneOfTheTrainingLocations()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_AIleadership;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.Add_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmAtOneofYourTrainingLocations_AddApprenticeshipUnit();

        await _venueAndDelivery_ApprenticeshipUnitPage.ChooseTheVenueDeliveryAndContinue_ApprenticeshipUnit(StandardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();
    }

    [When(@"^the provider is able to add the ApprenticeshipUnit delivered in employers locations$")]
    public async Task WhenTheProviderIsAbleToAddTheApprenticeshipUnitDeliveredInEmployersLocations()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_AIleadership;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();
        
        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.Add_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmAtEmployersLocations_AddApprenticeshipUnit();

        await _anyWhereInEngland_ApprenticeshipUnitPage.YesDeliverAnyWhereInEngland_AddApprenticeshipUnit(StandardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();
    }

    [When(@"^the provider is able to add the ApprenticeshipUnit delivered online$")]
    public async Task WhenTheProviderIsAbleToAddTheApprenticeshipUnitDeliveredOnline()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_AIleadership;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.Add_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmOnline_AddApprenticeshipUnit(StandardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();
    }

    [Then(@"^the provider cannot add a standard that is restricted for the provider$")]
    public async Task WhenTheProviderTriedToAddAStandardThatIsRestrictedForTheProvider()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().VFXArtistOrTechnicalDirector;

        await _manageTheStandardsYouDeliverPage.AccessAddStandard();

       await _selectAStandardPage.SelectAStandardAndFail(StandardName);
    }

    [Then(@"^the provider can add a standard that it restricted but with a date in the future$")]
    public async Task ThenTheProviderCanAddAStandardThatItRestrictedButWithADateInTheFuture()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().OralHealthPractitioner;

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails();

        await _yourContactInformationForThisStandardPage.Add_ContactInformation();

        await _whereWillThisStandardBeDeliveredPage.ConfirmAtOneofYourTrainingLocations_AddStandard();

        await _trainingVenuesPage.AccessSeeANewTrainingVenue_AddStandard();

        await _venueAndDeliveryPage.ChooseTheVenueDeliveryAndContinue();

        await _trainingVenuesPage.Save_NewTrainingVenue_Continue(StandardName);

        await _addAStandardPage.Save_NewStandard_Continue();
    }

    [Then(@"^the provider is able to add a regulated ApprenticeshipUnit$")]
    public async Task ThenTheProviderIsAbleToAddTheRegulatedApprenticeshipUnit()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_AIdelivery;

       await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(StandardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.Add_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmOnline_AddApprenticeshipUnit(StandardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();

        await _apprenticeshipUnit_SavedPage.GoToTrainingAndVenues();

        await _yourStandardsAndTrainingVenuesPage.VerifyHasBanner(StandardName, "Funding closing for new starts");

    }

    [Then(@"^the provider is able to delete the regulated ApprenticeshipUnit$")]
    public async Task ThenTheProviderIsAbleToDeleteTheRegulatedApprenticeshipUnit()
    {
        StandardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_AIdelivery;

        await _manageYourAppUnitPage.ManageAnAppUnitPage(StandardName);

        await _manageAnAppUnitPage.ClickDeleteAnApprenticeshipUnit();

        await _areYouSureDeleteAppUnitPage.DeleteAppUnit();

        await _manageYourAppUnitPage.VerifyAppUnitIsDeleted();
    }

     [Then(@"^the provider navigates to the standards page and applies the search and filter functionality$")]
    public async Task GivenTheProviderNavigatesToTheStandardsPage()
    {
        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();

        await _manageTheStandardsYouDeliverPage.SearchStandards("finance");

        await _manageTheStandardsYouDeliverPage.ClearSearch();
        
        await _manageTheStandardsYouDeliverPage.ApplyFilterStandards("Funding closed for new starts");
    }
}
