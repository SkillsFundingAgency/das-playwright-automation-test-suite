using SFA.DAS.FATe.UITests.Project.Tests.Pages;
using SFA.DAS.Framework.Hooks;
using SFA.DAS.ManagingStandards.UITests;
using SFA.DAS.AparAdmin.UITests;


namespace SFA.DAS.FATe.UITests.Project.Tests.StepDefinitions
{
    [Binding, Scope(Tag = "e2e")]
    public class E2EOverallSteps : FrameworkBaseHooks
    {
         private readonly FATeHomePage _fATeHomePage;
         private readonly Search_TrainingCourses_ApprenticeworkLocationPage _search_TrainingCourses_ApprenticeworkLocationPage;
         private readonly ApprenticeshipTrainingCoursesPage _apprenticeshipTrainingCoursesPage;
        public E2EOverallSteps(ScenarioContext context) : base(context) 
        {
            _fATeHomePage = new FATeHomePage(context);
            _search_TrainingCourses_ApprenticeworkLocationPage = new Search_TrainingCourses_ApprenticeworkLocationPage(context);
            _apprenticeshipTrainingCoursesPage = new ApprenticeshipTrainingCoursesPage(context);
        }
    

    [Then("the course should be visible in FATe")]
    public async Task ThenTheCourseShouldBeVisibleInFATe()
    {
       
    
        await Navigate(UrlConfig.FAT_BaseUrl);
        await _fATeHomePage.ClickStartNow();
        await _search_TrainingCourses_ApprenticeworkLocationPage.SelectTrainingTypes([TrainingType.ApprenticeshipUnits]);
        await _fATeHomePage.EnterCourseJobOrStandard("Advanced beauty therapist");
        await _fATeHomePage.ApplyFilters();
        await _apprenticeshipTrainingCoursesPage.SelectCourseByName("Advanced beauty therapist");
    
    }
}   
}