Feature: Product Navigation
  As a user of Parker.com
  I want to browse products from the Products menu
  So that I can view details of a selected product category

  @Products
  Scenario Outline: Navigate to product category
    Given I open the Parker homepage
    When I hover over the Products menu
    And I click on Category
    Then the <Category> page should be displayed

    Examples:
      | Category    |
      | Fittings and Quick Couplings  |
    
