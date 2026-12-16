namespace SFA.DAS.EmployerPortal.UITests.Project.Pages.CreateAccount;

public class ChangeYourUserDetailsPage(ScenarioContext context) : EmployerPortalBasePage(context)
{
    public override async Task VerifyPage() => await Assertions.Expect(page.Locator(".govuk-heading-xl")).ToContainTextAsync("Change your user details");

    public async Task<ConfirmYourUserDetailsPage> EnterName()
    {
        // The service rejects the form if the name is unchanged, so pick a name different from the current one
        var currentFullName = employerPortalDataHelper.FullName;
        RandomPersonNameHelper newName;
        do { newName = new RandomPersonNameHelper(); } while ($"{newName.FirstName} {newName.LastName}" == currentFullName);

        employerPortalDataHelper.FirstName = newName.FirstName;
        employerPortalDataHelper.LastName = newName.LastName;

        await page.GetByRole(AriaRole.Textbox, new() { Name = "First name" }).FillAsync(employerPortalDataHelper.FirstName);

        await page.GetByRole(AriaRole.Textbox, new() { Name = "Last name" }).FillAsync(employerPortalDataHelper.LastName);

        await page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();

        return await VerifyPageAsync(() => new ConfirmYourUserDetailsPage(context));
    }
}