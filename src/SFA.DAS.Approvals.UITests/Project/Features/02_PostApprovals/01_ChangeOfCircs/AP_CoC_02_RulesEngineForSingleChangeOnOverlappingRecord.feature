Feature: AP_CoC_02_RulesEngineForSingleChangeOnOverlappingRecord

Data Requirements:
	- Employer Account: <PostApprovalsLevyUser>
	- Provider Account: <ProviderConfig>
	- FirstName:DoNotUse_TestData
	- LastName: CoCApprentice2
	- ULN: any
	- firstRecord: '2025-09-15 - 2026-09-15'		
	- firstRecord: '2026-12-15 - 2027-12-15'		
	- Training Course: Standard training course


#Note:	This test is only to validate the rules engine for single change of circumstance request.
#		db and UI validation are not in scope of this test. 

@api
@postapprovals
Scenario: AP_CoC_02_Rules Engine For Single Change On Overlapping Record
	Given a "Live" apprenticeship record exists for learner with Firstname: "DoNotUse_TestData" and LastName: "CoCApprentice2"
	Given the apprenticeship record has following initial values:
		| FirstName         | LastName       | TrainingCode | Cost | TrainingPrice | EndPointAssessmentPrice | StartDate | ActualStartDate | EndDate    | DateOfBirth | EMail                             |
		| DoNotUse_TestData | CoCApprentice2 |          119 | 5500 |          5000 |                     500 | 2026-12-01| 2026-12-15      | 2026-12-01 | 2000-01-01  | 6452853146@l38cxwya.mailosaur.net |
	When a CoC request is made with below payload
	Then the response is as per table below		
		| changeType		| old               | new                   | responseCode | responseBody                                                                        |
		| Firstname			| DoNotUse_TestData | DoNotUse_TestData_New |          201 | AutoApproved                                                                        |
		| Lastname			| CoCApprentice2    | CoCApprentice2_New    |          201 | AutoApproved                                                                        |
		| PlannedEndDate	| 2029-10-01        | 2028-10-15            |          201 | AutoApproved                                                                        |
		| StartDate			| 2026-09-09        | 2026-10-01            |          201 | AutoApproved                                                                        |
				
