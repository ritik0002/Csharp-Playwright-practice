Feature: Cart


Background: 
    Given the user is logged in as a standard user
    And the user is on the inventory page
Scenario: User can add an item to the cart and see it in the cart page
    When the user adds the Sauce Labs Backpack to the cart
    And the user opens the cart
    Then the cart page should display "Sauce Labs Backpack"

