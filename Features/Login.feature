
Feature: Login
  In order to use Parker.com
  As a valid user
  I want to be able to login

  Scenario: Successful login
    Given I open the Parker home page
    When I login with valid credentials
    Then I Click on Sign in