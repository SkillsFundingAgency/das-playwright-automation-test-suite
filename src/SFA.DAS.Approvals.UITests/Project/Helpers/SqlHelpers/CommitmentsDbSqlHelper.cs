using SFA.DAS.Approvals.UITests.Project.Helpers.DataHelpers;
using SFA.DAS.Approvals.UITests.Project.Helpers.DataHelpers.ApprenticeshipModel;
using System;

namespace SFA.DAS.Approvals.UITests.Project.Helpers.SqlHelpers
{
    internal class CommitmentsDbSqlHelper(ObjectContext objectContext, DbConfig dbConfig) : SqlDbHelper(objectContext, dbConfig.CommitmentsDbConnectionString)
    {
        private readonly DbConfig _dbConfig = dbConfig;

        internal async Task UpdateCohortLastUpdatedDate(string cohortRef, DateTime lastUpdatedDate)
        {
            string query = $"UPDATE Commitment SET LastUpdatedOn = '{lastUpdatedDate.ToString("yyyy-MM-dd")}' WHERE Reference = '{cohortRef}'";
            await ExecuteSqlCommand(query);
        }

        internal async Task<string> GetWithPartyValueFromCommitmentsDb(string cohortRef)
        {
            string query = $"SELECT WithParty FROM Commitment WHERE Reference = '{cohortRef}'";
            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }

        internal async Task<List<string>> GetCohortRefAndLearnerDataIdFromCommitmentsDb(int ukprn, int accountLegalEntityId, int withParty, int isDraft, int approvals)
        {
            string query =
                @$"SELECT TOP (1)
                        c.Reference,
                        a.LearnerDataId,
                        a.FirstName,
                        a.LastName
                    FROM dbo.Commitment c
                    INNER JOIN dbo.Apprenticeship a
                        ON c.Id = a.CommitmentId
                    WHERE c.ProviderId = {ukprn}
                        AND c.AccountLegalEntityId = {accountLegalEntityId}
                        AND a.LearnerDataId IS NOT NULL
                        -- AND c.TransferSenderId IS NOT NULL
                        AND c.IsDraft = {isDraft}
                        AND c.IsFullApprovalProcessed = 0
                        AND c.IsDeleted = 0
                        AND c.Approvals = {approvals}
                        AND c.WithParty = {withParty}
                        AND c.CreatedOn < DATEADD(DAY, -1, GETDATE())
                        AND c.ChangeOfPartyRequestId IS NULL
                        AND c.PledgeApplicationId IS NULL
                        AND a.PaymentStatus = 0
                        AND a.CloneOf IS NULL
                        AND a.ContinuationOfId IS NULL
                        AND a.DeliveryModel = 0
                        AND (
                            SELECT COUNT(*)
                            FROM dbo.Apprenticeship a2
                            WHERE a2.ULN = a.ULN
                        ) = 1
                    ORDER BY c.CreatedOn DESC";

            return await GetData(query);
        }

        internal async Task<Apprenticeship> GetApprenticeDetailsFromCommitmentsDb(Apprenticeship apprenticeship, string additionalWhereFilter = null)
        {
            var details = await GetApprenticeDetails(apprenticeship.ProviderDetails.Ukprn, apprenticeship.EmployerDetails.AccountLegalEntityId, additionalWhereFilter);

            apprenticeship.ApprenticeDetails.ApprenticeshipId = Convert.ToInt32(details[0]);
            apprenticeship.ApprenticeDetails.ULN = details[1].ToString();
            apprenticeship.ApprenticeDetails.FirstName = details[2].ToString();
            apprenticeship.ApprenticeDetails.LastName = details[3].ToString();
            apprenticeship.ApprenticeDetails.DateOfBirth = Convert.ToDateTime(details[4].ToString());
            apprenticeship.TrainingDetails.LarsCode = details[5];
            apprenticeship.TrainingDetails.LearningType = details[5].ToString().Contains("ZSC") ? 2 : 0;
            apprenticeship.ReservationID = details[6];
            apprenticeship.Cohort.Reference = details[7];
            apprenticeship.ApprenticeDetails.Email = details[8];
            apprenticeship.TrainingDetails.StartDate = Convert.ToDateTime(details[9]);
            apprenticeship.TrainingDetails.EndDate = Convert.ToDateTime(details[10]);
            apprenticeship.TrainingDetails.TotalPrice = Convert.ToInt32(details[11]);
            apprenticeship.TrainingDetails.TrainingPrice = Convert.ToInt32(details[11]);
            apprenticeship.TrainingDetails.AcademicYear = AcademicYearDatesHelper.GetCurrentAcademicYear();
            apprenticeship.TrainingDetails.ConsumerReference = details[12];
            apprenticeship.TrainingDetails.CourseTitle = details[13];

            return apprenticeship;
        }

        private async Task<List<string>> GetApprenticeDetails(int ukprn, int accountLegalEntityId, string additionalWhereFilter = null)
        {
            string query =
                @$"SELECT TOP(1) a.Id, a.ULN, a.FirstName, a.LastName, a.DateOfBirth, a.TrainingCode, a.ReservationId, c.Reference, a.Email, a.StartDate, a.EndDate, a.Cost, a.ProviderRef, a.TrainingName
                    FROM [dbo].[Commitment] c
                    INNER JOIN [dbo].[Apprenticeship] a
                    ON c.id = a.CommitmentId
                    INNER JOIN [dbo].[Standard] std
                    ON a.TrainingCode = CONVERT(NVARCHAR(MAX), std.LarsCode)
                    Where c.ProviderId = {ukprn}
                    AND c.AccountLegalEntityId = {accountLegalEntityId}
                    AND a.TrainingCode NOT LIKE '%-%'
                    AND std.EffectiveTo is NULL
                    {additionalWhereFilter}
                    Order by c.CreatedOn DESC";

            return await GetData(query);
        }

        internal async Task<string> GetValueFromApprenticeshipTable(string columnName, string ULN)
        {
            string query = $"SELECT TOP(1) {columnName} FROM [dbo].[Apprenticeship] WHERE ULN = '{ULN}'";
            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }

        internal async Task<List<string>> GetValuesFromApprenticeshipTable(string columnName, int apprenticeshipId)
        {
            string query = $@"select {columnName}
                                from Apprenticeship
                                WHERE Id = {apprenticeshipId}";
            return await GetData(query);
        }

        internal async Task ResetPaymentStatus(int apprenticeshipId)
        {
            string query = $@"UPDATE Apprenticeship
                                Set paymentstatus = 1, stopdate = null, pausedate = null, completionDate = null, WithdrawnReasonCode = null, MadeRedundant = 0,
                                paymentFreezeDate = null, FreezePaymentsReason = null
                                WHERE Id = {apprenticeshipId};

                            Delete [dbo].[LearningChangeHistory] Where apprenticeshipid = {apprenticeshipId};";

            await ExecuteSqlCommand(query);
        }

        internal async Task<List<string>> GetEmploymentCheckValuesFromCommitmentsDb(int apprenticeshipId)
        {
            string query = $"SELECT * FROM [dbo].[EmployerVerificationRequest] WHERE ApprenticeshipId = {apprenticeshipId}";
            var result = await GetData(query);
            return result ?? new List<string>();
        }

        internal async Task ResetEmploymentCheckValuesInCommitmentsDb(int apprenticeshipId)
        {
            var date = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
            string query = $@"UPDATE [dbo].[EmployerVerificationRequest]
                            SET Created = '{date}', Updated = '{date}', LastCheckedDate = '{date}', Employed = NULL, Status = 0, Notes = NULL
                            WHERE apprenticeshipid = {apprenticeshipId}";
            await ExecuteSqlCommand(query);
        }

        internal async Task UpdateApprenticeshipStopDateAndWithdrawnCode(int apprenticeshipId, DateTime stopDate)
        {
            string query = $"UPDATE Apprenticeship SET StopDate = '{stopDate.ToString("yyyy-MM-dd")}', WithdrawnReasonCode = 29 WHERE Id = {apprenticeshipId}";
            await ExecuteSqlCommand(query);
        }
        internal async Task ClearCocRequestInCommitmentsDb(int apprenticeshipId)
        {
            string query = $@"DELETE [dbo].[ApprovalFieldRequest]
                                WHERE ApprovalRequestId IN (SELECT Id from [dbo].[ApprovalRequest] WHERE ApprenticeshipId = {apprenticeshipId})";
            await ExecuteSqlCommand(query);

            string query2 = $@"DELETE [dbo].[ApprovalRequest] 
                                WHERE ApprenticeshipId = {apprenticeshipId}";
            await ExecuteSqlCommand(query2);
        }

        internal async Task<string> GetApprovalRequestStatusFromCommitmentsDb(int apprenticeshipId)
        {
            string query = $@"SELECT TOP(1) [Status] 
                                FROM [dbo].[ApprovalRequest] 
                                WHERE ApprenticeshipId = {apprenticeshipId}
                                ORDER BY Created DESC";
            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }

        internal async Task<string> GetApprovalFieldRequestStatusFromCommitmentsDb(int apprenticeshipId)
        {
            string query = $@"SELECT TOP (1) [Status] 
                                FROM [dbo].[ApprovalFieldRequest]
                                WHERE ApprovalRequestId = 
                                    (
                                        SELECT TOP(1) [Id] FROM [dbo].[ApprovalRequest] 
                                        WHERE ApprenticeshipId = {apprenticeshipId} 
                                        ORDER BY Created DESC
                                    )";
            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }



                internal async Task<string> GetProviderCohortWhichIsWithEmployer(int ukprn, int EmployerAccountId)
        {
            string query = $@"SELECT top (1) Reference
                                  FROM [dbo].[Commitment]
                                  Where ProviderId = {ukprn}
                                  And EmployerAccountId = {EmployerAccountId}
                                  AND IsDeleted = 0
                                  And WithParty = 1
                                  AND ChangeOfPartyRequestId is null
                                  Order by CreatedOn DESC";

            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }

        
        internal async Task<string> GetProviderCohortWithChangeOfParty(int ukprn, int EmployerAccountId)
        {
            string query = $@"SELECT top (1) Reference
                                  FROM [dbo].[Commitment]
                                  Where ProviderId = {ukprn}
                                  And EmployerAccountId = {EmployerAccountId}
                                  AND IsDeleted = 0
                                  And WithParty = 2
                                  AND ChangeOfPartyRequestId is not null
                                  Order by CreatedOn DESC";

            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }

       internal async Task<string> GetProviderCohortWithTransferSender(int ukprn)
        {
            string query = $@"SELECT top (1) Reference
                                  FROM [dbo].[Commitment]
                                  Where ProviderId = {ukprn}                                  
                                  AND IsDeleted = 0
                                  And WithParty = 4
                                  AND ChangeOfPartyRequestId is null
                                  AND TransferSenderId is not null
                                  AND TransferApprovalStatus is not null
                                  Order by CreatedOn DESC";

            var result = await GetData(query);
            return result.FirstOrDefault() ?? string.Empty;
        }
    }
}