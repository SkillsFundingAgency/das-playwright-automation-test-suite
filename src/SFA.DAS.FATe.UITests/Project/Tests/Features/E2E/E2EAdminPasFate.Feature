Feature: Overall e2e of the system

@regression
@e2e
@apar
@restrictedcourses
Scenario: Admin unrestricts course for a provider, provider adds it to their offerings and it can be found in FATe
        Given the provider logs into old apar admin portal
        And the user navigates to restricted courses
        And the user selects Manage providers on course with LARS Code "695"
        When the user clicks to add a training provider
        And the user submits the UKPRN "10001259" to add
        And the user is asked to confirm that they want to allow this provider to offer this course and they click confirm
        And it is confirmed that the provider with UKPRN "10001259" has been added to the list
        When the provider logs into portal
        And the provider can add a standard, "Learning and skills assessor", that it restricted but with a date in the future
        Then the course should be visible in FATe