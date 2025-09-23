Feature: Product Purchase Availability  
  As a user of Parker.com  
  I want to check where I can buy a specific product  
  So that I can find purchase options for the product  

  @WhereToBuy  
  Scenario: Navigate to 'Where to Buy' for a specific product  
    Given I open the Parker homepage  
    When I hover over the Products menu 
    And I click on Category
    And I select category  
    And I select subcategory  
	And I select product from the listing
    Then I should be redirected to the page  
  