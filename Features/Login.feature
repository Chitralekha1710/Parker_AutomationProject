Feature: Login
  As a user
  I want to attempt login to Parker (demo)
  So that I can validate the login workflow up to submit

  @Login
  Scenario Outline: Attempt login with different credentials
    Given I open the Parker homepage
    When I navigate to the login page
    And I enter username "<Username>" and password "<Password>"
    Then I click the Sign In button


    Examples:
      | Username    | Password    |
      | user1@test.com | pass1     |

