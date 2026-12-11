using Azure;
using Microsoft.Playwright;
using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages;
using SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Steps;

[Binding]
public class MS_ContactDetails_Steps
{
    private readonly ManagingStandardsDataHelpers managingStandardsDataHelpers = new();
    private readonly ScenarioContext _context;
    private readonly ManageTheStandardsYouDeliverPage _manageTheStandardsYouDeliverPage;
    private readonly ManagingStandardsProviderHomePage _managingStandardsProviderHomePage;
    private readonly YourStandardsAndTrainingVenuesPage _yourStandardsAndTrainingVenuesPage;
    private readonly ContactDetailsPage _contactDetailsPage;
    private readonly SaveContactDetailsPage _saveContactDetailsPage;
    private readonly UpdateStandardsWithNewContactDetailsPage _updateStandardsWithNewContactDetailsPage;
    private readonly CheckDetailsPage _checkDetailsPage;
    private readonly ContactDetailsSavedPage _contactDetailsSavedPage;
    private readonly UpdateContactDetailsStandardPage _updateContactDetailsStandardPage;
    private readonly ManageAStandard_TeacherPage _manageAStandard_TeacherPage;

    public MS_ContactDetails_Steps(ScenarioContext context)
    {
        _context = context;
        _managingStandardsProviderHomePage = new ManagingStandardsProviderHomePage(context);
        _yourStandardsAndTrainingVenuesPage = new YourStandardsAndTrainingVenuesPage(context);
        _contactDetailsPage = new ContactDetailsPage(context);
        _saveContactDetailsPage = new SaveContactDetailsPage(context);
        _updateStandardsWithNewContactDetailsPage = new UpdateStandardsWithNewContactDetailsPage(context);
        _checkDetailsPage = new CheckDetailsPage(context);
        _contactDetailsSavedPage = new ContactDetailsSavedPage(context);
        _manageAStandard_TeacherPage = new ManageAStandard_TeacherPage(context);
        _updateContactDetailsStandardPage = new UpdateContactDetailsStandardPage(context);
        _manageTheStandardsYouDeliverPage = new ManageTheStandardsYouDeliverPage(context);
    }


    [Then("^the provider is able to update contact details$")]
    public async Task ThenTheProviderIsAbleToUpdateContactDetails()
    {

        await _managingStandardsProviderHomePage.NavigateToYourStandardsAndTrainingVenuesPage();

        await _yourStandardsAndTrainingVenuesPage.AccessContactDetails();

        await _contactDetailsPage.ChangeContactDetails();

        await _saveContactDetailsPage.ChangeEmailAndPhonenumberContactDetails();

        await _updateStandardsWithNewContactDetailsPage.NoDontUpdateExistingStandards();

        await _checkDetailsPage.ConfirmUpdateContactDetailsAndContinue();

        await _contactDetailsSavedPage.VerifyUpdatedContactDetails(managingStandardsDataHelpers.UpdatedEmailAddress,managingStandardsDataHelpers.ContactNumber);

        await _contactDetailsSavedPage.ReturnToManagingStandardsDashboard();
    }

    [Then("^the provider is able to update phone number only$")]
    public async Task ThenTheProviderIsAbleToUpdatePhoneNumberOnly()
    {

        await _yourStandardsAndTrainingVenuesPage.AccessContactDetails();

        await _contactDetailsPage.ChangeContactDetails();

        await _saveContactDetailsPage.ChangePhonenumberOnly();

        await _updateStandardsWithNewContactDetailsPage.NoDontUpdateExistingStandards();

        await _checkDetailsPage.ConfirmUpdateContactDetailsAndContinue();

        await _contactDetailsSavedPage.VerifyUpdatedContactDetails(managingStandardsDataHelpers.UpdatedContactNumber);

        await _contactDetailsSavedPage.ReturnToManagingStandardsDashboard();

    }

    [Then("^the provider is able to update email only$")]
    public async Task ThenTheProviderIsAbleToUpdateEmailOnly()
    {
        await _yourStandardsAndTrainingVenuesPage.AccessContactDetails();

        await _contactDetailsPage.ChangeContactDetails();

        await _saveContactDetailsPage.ChangeEmailOnly();

        await _updateStandardsWithNewContactDetailsPage.NoDontUpdateExistingStandards();

        await _checkDetailsPage.ConfirmUpdateContactDetailsAndContinue();

        await _contactDetailsSavedPage.VerifyUpdatedContactDetails( managingStandardsDataHelpers.NewlyUpdatedEmailAddress);

        await _contactDetailsSavedPage.ReturnToManagingStandardsDashboard();

    }

    [Then("^the provider is able to update contact details to all the standards$")]
    public async Task ThenTheProviderIsAbleToUpdateContactDetailsToAllTheStandards()
    {
        await _yourStandardsAndTrainingVenuesPage.AccessContactDetails();

        await _contactDetailsPage.ChangeContactDetails();

        await _saveContactDetailsPage.ChangeEmailAndPhonenumberContactDetails_Latest();

        await _updateStandardsWithNewContactDetailsPage.YesUpdateExistingStandards();

        await _updateContactDetailsStandardPage.YesUpdateAllStandardsContactDetails();

        await _checkDetailsPage.ConfirmUpdateContactDetailsAndContinue();

        await _contactDetailsSavedPage.VerifyUpdatedContactDetails(managingStandardsDataHelpers.EmailAddress, managingStandardsDataHelpers.NewlyUpdatedContactNumber);

        await _contactDetailsSavedPage.ReturnToManagingStandardsDashboard();
    }

    [Then("^the updated contact details are visible in the standard information section$")]
    public async Task ThenTheUpdatedContactDetailsAreVisibleInTheStandardInformationSection()
    {

        await _yourStandardsAndTrainingVenuesPage.AccessStandards_Apprenticeships();
        await _manageTheStandardsYouDeliverPage.AccessTeacher();
        await _manageAStandard_TeacherPage.VerifyUpdatedContactDetailsVisibleInStandard(managingStandardsDataHelpers.EmailAddress, managingStandardsDataHelpers.NewlyUpdatedContactNumber);
    }
}