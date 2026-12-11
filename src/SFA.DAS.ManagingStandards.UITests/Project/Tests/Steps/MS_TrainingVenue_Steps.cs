using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_TrainingVenue_Steps
{
    private readonly ScenarioContext _context;
    private readonly ManagingStandardsProviderHomePage _managingStandardsProviderHomePage;
    private readonly YourStandardsAndTrainingVenuesPage _yourStandardsAndTrainingVenuesPage;
    private readonly TrainingVenuesPage _trainingVenuesPage;
    private readonly SelectAddressPage _selectAddressPage;
    private readonly AddVenueDetailsPage _addVenueDetailsPage;
    private readonly VenueAddedPage _venueAddedPage;
    private readonly VenueDetailsPage _venueDetailsPage;
    public MS_TrainingVenue_Steps(ScenarioContext context)
    {
        _context = context;
        _managingStandardsProviderHomePage = new ManagingStandardsProviderHomePage(context);
        _yourStandardsAndTrainingVenuesPage = new YourStandardsAndTrainingVenuesPage(context);
        _trainingVenuesPage = new TrainingVenuesPage(context);
        _selectAddressPage = new SelectAddressPage(context);
        _addVenueDetailsPage = new AddVenueDetailsPage(context);
        _venueAddedPage = new VenueAddedPage(context);
        _venueDetailsPage = new VenueDetailsPage(context);
    }
    
    [Then(@"^the provider is able to add a new training venue$")]
    public async Task ThenTheProviderIsAbleToAddANewTrainingVenue()
    {
        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessTrainingLocations();

        await _trainingVenuesPage.AccessAddANewTrainingVenue();

        await _selectAddressPage.EnterPostcodeAndContinue();

        await _addVenueDetailsPage.AddVenueDetailsAndSubmit();

    }

    [Then(@"^the provider is able to update the new training venue$")]
    public async Task ThenTheProviderIsAbleToUpdateTheNewTrainingVenue()
    {
        await _trainingVenuesPage.AccessNewTrainingVenue_Added();

        await _venueAddedPage.Click_ChangeVenueName();

        await _venueDetailsPage.UpdateVenueDetailsAndSubmit();
    }
    
}