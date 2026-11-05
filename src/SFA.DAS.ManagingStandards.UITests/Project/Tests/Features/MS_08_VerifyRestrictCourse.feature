Feature: MS_08_VerifyRestrictCourse

  @managingstandards
  @apar
  @managingstandards08
  @managingstandardsadddeleteevapprenticeshipunit
  @regression
  Scenario: MS_08_VerifyRestrictCourse_Future_Past_NoDate
    Given the provider logs into old apar admin portal
    And the user navigates to restricted courses
    And the user selects Manage providers on course with LARS Code "272"
    And the user clicks to change the details of provider with UKPRN "10061102"
    When the user enters a date in the future "20-05-2027"
