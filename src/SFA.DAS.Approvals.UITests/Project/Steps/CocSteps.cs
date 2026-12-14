using SFA.DAS.Approvals.UITests.Project.Helpers;
using SFA.DAS.Approvals.UITests.Project.Helpers.API;
using SFA.DAS.Approvals.UITests.Project.Helpers.DataHelpers.ApprenticeshipModel;
using SFA.DAS.Approvals.UITests.Project.Helpers.TestDataHelpers;
using SFA.DAS.Approvals.UITests.Project.Models;
using System;


namespace SFA.DAS.Approvals.UITests.Project.Steps
{
    [Binding]
    internal class CocSteps
    {
        protected readonly ScenarioContext context;
        protected readonly ObjectContext objectContext;
        private readonly CommitmentsInnerApiClient commitmentsInnerApiClient;
        
        public CocSteps(ScenarioContext context, FeatureContext featureContext)
        {
            this.context = context;
            this.objectContext = context.Get<ObjectContext>();
            commitmentsInnerApiClient = context.Get<CommitmentsInnerApiClient>();            
        }

        [When(@"a CoC request is made with below payload")]
        public async Task WhenACoCRequestIsMadeWithBelowPayload()
        {
            //implemented in next step
        }

        [Then(@"the response is as per table below")]
        public Task ThenTheResponseIsAsPerTableBelow(DataTable dataTable) => ValidateRequestResponse(dataTable);

        public async Task ValidateRequestResponse(Table table)
        {            
            var apprenticeship = context.Get<List<Apprenticeship>>(ScenarioKeys.ListOfApprenticeship).FirstOrDefault();
            var learningKey = apprenticeship.ApprenticeDetails.LearningIdKey;
            var currentTrainingPrice = apprenticeship.TrainingDetails.TrainingPrice;
            var currentAssessmentPrice = apprenticeship.TrainingDetails.EpaoPrice;
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            int counter = 0;

            var request = new CoCApprovalRequest
            {
                learningKey = learningKey,
                apprenticeshipId = apprenticeship.ApprenticeDetails.ApprenticeshipId,
                uln = apprenticeship.ApprenticeDetails.ULN,
                learningType = Enum.GetName(typeof(LearningType), apprenticeship.TrainingDetails.LearningType),
                ukprn = apprenticeship.ProviderDetails.Ukprn.ToString(),
                approvedUri = $@"/learning/{learningKey}"
                
            };

            foreach (var row in table.Rows)
            {
                var changeType = row["changeType"];
                request.changes = new List<CoCApprovalFieldRequest> { };

                switch (changeType)
                {
                    case "TrainingPrice":
                        request.newPrices = new List<PriceRecord> {new PriceRecord{trainingPrice = int.Parse(row["new"]), assessmentPrice = currentAssessmentPrice, effectiveFrom = today}};
                        break;
                    case "AssessmentPrice":
                        request.newPrices = new List<PriceRecord> { new PriceRecord { trainingPrice = currentTrainingPrice, assessmentPrice = int.Parse(row["new"]), effectiveFrom = today } };
                        break;
                    case "StartDate":   //price episode(s) always accompny startDate change request
                        request.changes.Add(new CoCApprovalFieldRequest{changeType = changeType, data = new CoCData{old = row["old"], @new = row["new"] }});
                        request.newPrices = new List<PriceRecord> { new PriceRecord { trainingPrice = currentTrainingPrice, assessmentPrice = currentAssessmentPrice, effectiveFrom = row["new"] } };
                        break;
                    default:
                        request.changes.Add(new CoCApprovalFieldRequest { changeType = changeType, data = new CoCData { old = row["old"], @new = row["new"] } });
                        break;
                }


                var actualResponse = await commitmentsInnerApiClient.PutCoCApprovalRequest(request, learningKey);
                var expectedResponseCode = Enum.GetName(typeof(RequestResponse), int.Parse(row["responseCode"]));
                var expectedResponseBody = row["responseBody"];

                Assert.AreEqual(expectedResponseCode, actualResponse.StatusCode.ToString(), $"Expected response code: {expectedResponseCode}, but got: {actualResponse.StatusCode}");
                Assert.IsTrue(actualResponse.Content.Contains(expectedResponseBody), $"Expected response body: {expectedResponseBody}, but got: {actualResponse.Content}");

                objectContext.SetConsoleAndDebugInformation($"successfully verified row #{counter} for response code: {row["responseCode"]} and message: {row["responseBody"]}");

                counter++;
            }

        }

        
       
        


    }
}
