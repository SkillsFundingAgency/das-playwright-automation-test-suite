namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;


    public class UpdateStandardsWithNewContactDetailsPage(ScenarioContext context) : VenueAndDelivery_ApprenticeshipUnitPage(context)
    {
        public override async Task VerifyPage()
        {
            await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("Update your contact details for standards and apprenticeship units");
        }

        public async Task<CheckDetailsPage> NoDontUpdateExistingStandards()
        {
            await page.GetByRole(AriaRole.Radio, new() { Name = "No, I just want to save them as an option for when I add a new type of training" }).CheckAsync();

            await page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();

            return await VerifyPageAsync(() => new CheckDetailsPage(context));
        }
        public async Task<UpdateContactDetailsStandardPage> YesUpdateExistingStandards()
        {
            await page.GetByRole(AriaRole.Radio, new() { Name = "Yes, I want to choose which standards and apprenticeship units will use these details"}).CheckAsync();

            await page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();

            return await VerifyPageAsync(() => new UpdateContactDetailsStandardPage(context));
        }
    }
