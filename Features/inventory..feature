Feature: Inventory

	Background:
		Given the user is logged in as a standard user

	Scenario: Inventory displays the products page and six items
		Then the inventory title should be "Products"
		And six inventory items should be displayed

	Scenario: User can add and remove an item from the cart
		When the user adds the Sauce Labs Backpack to the cart
		Then the cart badge should show "1"
		When the user removes the Sauce Labs Backpack from the cart
		Then the cart badge should not be visible

	Scenario: User can sort inventory by price low to high
		When the user sorts the inventory by "lohi"
		Then the first inventory item should be "Sauce Labs Onesie"

	Scenario: User can sort inventory by name Z to A
		When the user sorts the inventory by "za"
		Then the first inventory item should be "Test.allTheThings() T-Shirt (Red)"

	Scenario: User can open the cart from inventory
		When the user opens the cart
		Then the user should be redirected to the cart page

	Scenario: User can log out from inventory
		When the user opens the menu and logs out
		Then the user should be redirected to the login page
