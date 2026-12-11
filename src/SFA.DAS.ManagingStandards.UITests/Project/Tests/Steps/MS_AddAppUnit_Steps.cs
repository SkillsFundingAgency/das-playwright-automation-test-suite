using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_AddAppUnit_Steps
{
    string standardName = string.Empty;
    private readonly ScenarioContext _context;
    private readonly ManagingStandardsProviderHomePage _managingStandardsProviderHomePage;
    private readonly ManageYourAppUnitPage _manageYourAppUnitPage;
    private readonly ManageAnAppUnitPage _manageAnAppUnitPage;
    private readonly YourStandardsAndTrainingVenuesPage _yourStandardsAndTrainingVenuesPage;
    private readonly AddAStandardPage _addAStandardPage;
    private readonly SelectAStandardPage _selectAStandardPage;
    private readonly UseYourSavedContactDetailsPage _useYourSavedContactDetailsPage;
    private readonly YourContactInformationForThisAppUnit _yourContactInformationForThisAppUnitPage;
    private readonly WhereWillThisAppUnitBeDeliveredPage _whereWillThisAppUnitBeDeliveredPage;
    private readonly VenueAndDelivery_ApprenticeshipUnitPage _venueAndDelivery_ApprenticeshipUnitPage;
    private readonly AnyWhereInEngland_ApprenticeshipUnitPage _anyWhereInEngland_ApprenticeshipUnitPage;
    private readonly ApprenticeshipUnit_SavedPage _apprenticeshipUnit_SavedPage;
    private readonly AreYouSureDeleteAppUnitPage _areYouSureDeleteAppUnitPage;
    private readonly WhereCanYouDeliverTrainingPage _whereCanYouDeliverTrainingPage;
    private readonly AddYourDeliveryForecastPage _addYourDeliveryForecastPage;
    private readonly EnterYourDeliveryForecastPage _enterYourDeliveryForecastPage;

    public MS_AddAppUnit_Steps(ScenarioContext context)
    {
        _context = context;
        _managingStandardsProviderHomePage = new ManagingStandardsProviderHomePage(context);
        _manageYourAppUnitPage = new ManageYourAppUnitPage(context);
        _manageAnAppUnitPage = new ManageAnAppUnitPage(context, standardName);
        _yourStandardsAndTrainingVenuesPage = new YourStandardsAndTrainingVenuesPage(context);
        _addAStandardPage = new AddAStandardPage(context, standardName);
        _selectAStandardPage = new SelectAStandardPage(context);
        _useYourSavedContactDetailsPage = new UseYourSavedContactDetailsPage(context);
        _yourContactInformationForThisAppUnitPage = new YourContactInformationForThisAppUnit(context);
        _whereWillThisAppUnitBeDeliveredPage = new WhereWillThisAppUnitBeDeliveredPage(context);
        _whereCanYouDeliverTrainingPage = new WhereCanYouDeliverTrainingPage(context);
        _venueAndDelivery_ApprenticeshipUnitPage = new VenueAndDelivery_ApprenticeshipUnitPage(context);
        _anyWhereInEngland_ApprenticeshipUnitPage = new AnyWhereInEngland_ApprenticeshipUnitPage(context);
        _apprenticeshipUnit_SavedPage = new ApprenticeshipUnit_SavedPage(context);
        _areYouSureDeleteAppUnitPage = new AreYouSureDeleteAppUnitPage(context);
        _addYourDeliveryForecastPage = new AddYourDeliveryForecastPage(context);
        _enterYourDeliveryForecastPage = new EnterYourDeliveryForecastPage(context, standardName);
    }

    [Then(@"^the provider is able to delete the new application unit$")]
    public async Task ThenTheProviderIsAbleToDeleteNewApplicationUnit()
    {

        await _manageAnAppUnitPage.ClickDeleteAnApprenticeshipUnit();

        await _areYouSureDeleteAppUnitPage.DeleteAppUnit();

        await _manageYourAppUnitPage.VerifyAppUnitIsDeleted();
    }

    [Then(@"^the provider is able to view the new application unit$")]
    public async Task ThenTheProviderIsAbleToViewNewApplicationUnit()
    {
        await _manageAnAppUnitPage.GoToManageYourAppUnitPage();

        await _manageYourAppUnitPage.ManageAnAppUnitPage(standardName);
    }

    [Then(@"^the provider is able to edit the new application unit via confirmation page$")]
    public async Task ThenTheProviderIsAbleToEditNewApplicationUnit()
    {
        await _apprenticeshipUnit_SavedPage.GoToTrainingAndVenues();

        await _manageYourAppUnitPage.ManageAnAppUnitPage(standardName);

        await _manageAnAppUnitPage.EditContactDetails();

        await _yourContactInformationForThisAppUnitPage.Edit_ContactInformation_ApprenticeshipUnit(standardName);

        await _manageAnAppUnitPage.VerifyUpdatedWedsite();     

        await _manageAnAppUnitPage.EditNationalProviderDetails();

        await _anyWhereInEngland_ApprenticeshipUnitPage.EditDeliverAnyWhereInEnglandToYes(standardName);

        await _manageAnAppUnitPage.EditNationalProviderDetails();

        await _anyWhereInEngland_ApprenticeshipUnitPage.NoDeliverAnyWhereInEngland();

        await _whereCanYouDeliverTrainingPage.SelectRegionsAndConfirm(["North Yorkshire"], standardName);

        await _manageAnAppUnitPage.VerifyUpdatedRegion("North Yorkshire");
    }

    [Then(@"^the provider is able to add a new application unit with different contact$")]
    public async Task ThenTheProviderIsAbleToAddANewApplicationUnitWithDifferentContact()
    {
        standardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_Electricvehicle;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();
        
        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(standardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.NoDontUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.AddAll_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmAllLocations_AddApprenticeshipUnit();

        await _venueAndDelivery_ApprenticeshipUnitPage.ChooseTheVenueDeliveryAndContinueToDeliver_ApprenticeshipUnit();

        await _anyWhereInEngland_ApprenticeshipUnitPage.YesDeliverAnyWhereInEngland_AddApprenticeshipUnit(standardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();
    }

    [Then(@"^the provider can add delivery forecast$")]
    public async Task ThenTheProviderCanAddADeliveryForecast()
    {

       await _apprenticeshipUnit_SavedPage.GoToProviderHomePage();

       await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

       await _yourStandardsAndTrainingVenuesPage.AccessDeliveryForecast();

       await _addYourDeliveryForecastPage.SelectAppUnit(standardName);

       await _enterYourDeliveryForecastPage.EnterAppUnitForecast();
    }


    [Then(@"^the provider is able to add a new application unit with regions$")]
    public async Task ThenTheProviderIsAbleToAddANewApplicationUnit()
    {
        standardName = _context.Get<ManagingStandardsDataHelpers>().Apprenticeshipunit_Electricvehicle;

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();
        
        await _yourStandardsAndTrainingVenuesPage.AccessStandards_ApprenticeshipsUnits();

        await _manageYourAppUnitPage.AccessAddApprenticeshipUnit();

        await _selectAStandardPage.SelectAStandardAndContinue(standardName);

        await _addAStandardPage.YesStandardIsCorrectAndContinue_ApprenticeshipUnit();

        await _useYourSavedContactDetailsPage.YesUseExistingContactDetails_ApprenticeshipUnit();

        await _yourContactInformationForThisAppUnitPage.Add_ContactInformation_ApprenticeshipUnit();

        await _whereWillThisAppUnitBeDeliveredPage.ConfirmAtEmployersLocations_AddApprenticeshipUnit();

        await _anyWhereInEngland_ApprenticeshipUnitPage.NoDeliverAnyWhereInEngland();

        await _whereCanYouDeliverTrainingPage.SelectRegionsAndContinue(["Derby", "Derbyshire", "Lincolnshire"], standardName);

        await _addAStandardPage.Save_NewApprenticeshipUnit_Continue();
    }
   
}