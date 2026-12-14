namespace SFA.DAS.ManagingStandards.UITests.Project.Tests.Pages.AddManageStandards;

public class ManageYourAppUnitPage(ScenarioContext context) : ManagingStandardsBasePage(context)
{
    public override async Task VerifyPage()
    {
        await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("Manage your apprenticeship units");
    }

    public async Task VerifyAppUnitIsDeleted()
    {
        await Assertions.Expect(page.Locator(".govuk-notification-banner__content").GetByRole(AriaRole.Paragraph)).ToContainTextAsync("has been deleted");
    }
    public async Task<SelectAStandardPage> AccessAddApprenticeshipUnit()
    {
        await page.GetByRole(AriaRole.Link, new() { Name = "Add an apprenticeship unit" }).ClickAsync();

        return await VerifyPageAsync(() => new SelectAStandardPage(context, "Add an apprenticeship unit"));
    }

    public async Task<ManageAnAppUnitPage> ManageAnAppUnitPage(string standardName)
    {
        await page.GetByRole(AriaRole.Link, new() { Name = standardName }).ClickAsync();

        return await VerifyPageAsync(() => new ManageAnAppUnitPage(context, standardName));
    }

}
