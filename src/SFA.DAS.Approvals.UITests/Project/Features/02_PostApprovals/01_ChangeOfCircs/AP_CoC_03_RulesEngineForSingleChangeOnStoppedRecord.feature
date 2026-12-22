Feature: AP_CoC_03_RulesEngineForSingleChangeOnStoppedRecord

Data Requirements:
	- Employer Account: <PostApprovalsLevyUser>
	- Provider Account: <ProviderConfig>
	- FirstName:DoNotUse_TestData
	- LastName: CoCApprentice3
	- ULN: any
	- StartDate: '2026-10-15'
	- StopDate: '2026-11-01'
	- Training Course: Standard training course


#Note:	This test is only to validate the rules engine for single change of circumstance request.
#		db and UI validation are not in scope of this test. 

@api
@postapprovals
Scenario: AP_CoC_03_Rules Engine For Single Change on STOPPED record
	Given a "Stopped" apprenticeship record exists for learner with Firstname: "DoNotUse_TestData" and LastName: "CoCApprentice3"
	Given the apprenticeship record has following initial values:
		| FirstName         | LastName       | TrainingCode | Cost | TrainingPrice | EndPointAssessmentPrice | StartDate | ActualStartDate | StopDate   |EndDate    | DateOfBirth | EMail                             |
		| DoNotUse_TestData | CoCApprentice3 |          274 | 5500 |          5000 |                     500 | 2026-06-01| 2026-06-15      | 2026-11-01 |2029-10-01 | 2000-01-01  | 8252852474@l38cxwya.mailosaur.net |
	When a CoC request is made with below payload
	Then the response is as per table below		
		| changeType		| old               | new                   | responseCode | responseBody                                                                        |
		| Firstname			| DoNotUse_TestData | DoNotUse_TestData_New |          201 | AutoApproved                                                                        |
		| Lastname			| CoCApprentice3    | CoCApprentice3_New    |          201 | AutoApproved                                                                        |
		| PlannedEndDate	| 2029-10-01        | 2028-10-15            |          201 | AutoApproved                                                                        |
		| StartDate			| 2026-09-09        | 2026-10-01            |          201 | AutoApproved                                                                        |
		| StartDate			| 2026-10-15        | 2026-09-15            |          201 | EmployerApprovalRequested                                                           |
		| StartDate			| 2026-10-15        | 2026-08-15            |          201 | EmployerApprovalRequested                                                           |
		| StartDate			| 2026-10-15        | 2026-10-15            |          400 | New and Old values cannot be the same                                               |
		| StartDate			| 2026-10-15        | 2028-10-01            |          201 | The start date must be no later than one year after the end of the current teaching |
		| StartDate			| 2026-10-15        | 2025-10-15            |          201 | The earliest start date you can use is 08 2026                                      |
		| StartDate			| 2026-10-15        | 2026-12-15            |          201 | The start date must not be after the stop date                                      |
		| TrainingPrice		| -                 | 100					|          201 | AutoApproved                                                           |	
		| AssessmentPrice	| -                 | 100					|          201 | AutoApproved                                                           |	
		| TrainingPrice		| -                 | 0						|          201 | The price change has a trainingPrice of zero or less                                                           |	
		| AssessmentPrice	| -                 | 99999					|          201 | The total cost must be £100,000 or less                                                           |	
		| AssessmentPrice	| -                 | 10000					|          201 | EmployerApprovalRequested                                                           |	
		| TrainingPrice		| -                 | 10000					|          201 | EmployerApprovalRequested                                                           |	

		