namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

    public class CheckDetailsPage(ScenarioContext context) : VenueAndDelivery_ApprenticeshipUnitPage(context)
    {
        public override async Task VerifyPage()
        {
            await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("Check details");
        }

        public async Task<ContactDetailsSavedPage> ConfirmUpdateContactDetailsAndContinue()
        {
            await (await page.GetByRole(AriaRole.Button, new() { Name = "Confirm" }).IsVisibleAsync()
             ? page.GetByRole(AriaRole.Button, new() { Name = "Confirm" })
             : page.GetByRole(AriaRole.Button, new() { Name = "Continue" })).ClickAsync();

            return await VerifyPageAsync(() => new ContactDetailsSavedPage(context));
        }
    }