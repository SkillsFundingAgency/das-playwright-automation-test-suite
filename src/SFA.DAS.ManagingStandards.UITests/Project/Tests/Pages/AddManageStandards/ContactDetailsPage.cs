namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;


    public class ContactDetailsPage(ScenarioContext context) : VenueAndDelivery_ApprenticeshipUnitPage(context)
    {
        public override async Task VerifyPage()
        {
            await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("Contact details");
        }

        public async Task<SaveContactDetailsPage> ChangeContactDetails()
        {

            await page.GetByRole(AriaRole.Link, new() { Name = "Change" }).ClickAsync();

            return await VerifyPageAsync(() => new SaveContactDetailsPage(context));
        }
    }