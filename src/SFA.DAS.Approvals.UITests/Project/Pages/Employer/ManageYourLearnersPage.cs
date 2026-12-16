using SFA.DAS.Approvals.UITests.Project.Pages.Provider;
using System;
using System.Text.RegularExpressions;

namespace SFA.DAS.Approvals.UITests.Project.Pages.Employer
{
    internal class ManageYourLearnersPage(ScenarioContext context) : ApprovalsBasePage(context)
    {
        #region locators
        private ILocator statusLocator => page.Locator("tbody.govuk-table__body tr.govuk-table__row:first-of-type td[data-label='Learner status'] strong");
        private ILocator searchBox => page.Locator("input#searchTerm[name='searchTerm']");
        private ILocator searchButton => page.Locator("button.govuk-button.das-search-form__button", new() { HasTextString = "Search" });
        private ILocator cell(string label) => page.Locator($"td[data-label='{label}']").First;
        private ILocator apprenticeLink(string apprenticeName) => page.GetByRole(AriaRole.Link, new () { Name = apprenticeName });
        #endregion

        public override async Task VerifyPage()
        {
            await Assertions.Expect(page.Locator("h1").First).ToContainTextAsync("Manage your learners");
        }

        internal async Task<ApprenticeDetails_ProviderPage> SelectViewCurrentApprenticeDetails(string ULN, string name)
        {
            await SearchApprentice(ULN);
            await page.GetByRole(AriaRole.Link, new() { Name = name }).ClickAsync();
            return await VerifyPageAsync(() => new ApprenticeDetails_ProviderPage(context, name));
        }

        internal async Task SearchApprentice(string ULN, string name)
        {
            var apprenticeLink = page.GetByRole(AriaRole.Link, new() { Name = name });
            
            if (await searchBox.IsVisibleAsync())       //search box and other filters only become available when ther eare more than 20 apprentices
            {
                await SearchApprentice(ULN);
            }

            // Searching reloads the page, so auto-wait for the result rather than counting links on the current page.
            await Assertions.Expect(apprenticeLink.First).ToBeVisibleAsync();

            string status = await statusLocator.InnerTextAsync();
            context.Get<ObjectContext>().SetDebugInformation($"A '{status.ToUpper()}' Apprenticeship record found for ULN: {ULN} and Name: {name} in Employer Portal");
        }

        internal async Task VerifyApprentice(string uln, string name)
        {
            if (await searchBox.CountAsync() > 0)
                await SearchApprentice(uln);
            var row = page.GetByRole(AriaRole.Row).Filter(new() { Has = apprenticeLink(name) });
            await Assertions.Expect(row).ToHaveCountAsync(1);
            await Assertions.Expect(row.Locator("td[data-label='Learner status'] strong")).ToHaveTextAsync(new Regex("Waiting to start|Live"));
        }

        internal async Task<LearnerDetailsPage> OpenFirstItemFromTheList(string apprenticeName)
        {
            await apprenticeLink(apprenticeName).ClickAsync();
            return await VerifyPageAsync(() => new LearnerDetailsPage(context, apprenticeName));
        }

        internal async Task<string> GetEmploymentStatus() => await cell("Employment status").InnerTextAsync();
 

        private async Task SearchApprentice(string ULN)
        {
            await searchBox.FillAsync("");
            await searchBox.FillAsync(ULN);
            await searchButton.ClickAsync();
        }


    }
}
