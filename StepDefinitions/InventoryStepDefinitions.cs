using Microsoft.Playwright;
using Reqnroll;
using TestProject1.Pages;
using TestProject1.Utilities;

namespace TestProject1.StepDefinitions
{
    [Binding]
    public class InventoryStepDefinitions
    {
        private readonly IPage _page;
        private readonly InventoryPage _inventoryPage;

        public InventoryStepDefinitions(ScenarioContext scenarioContext)
        {
            _page = scenarioContext.Get<IPage>("Page");
            _inventoryPage = new InventoryPage(_page);
        }

        [Given("the user is logged in as a standard user")]
        public async Task GivenTheUserIsLoggedInAsAStandardUser()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.NavigateAsync();
            await loginPage.LoginAsync("standard_user", "secret_sauce");
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.ProductsUrl);
        }

        [Then("the inventory title should be {string}")]
        public async Task ThenTheInventoryTitleShouldBe(string title)
        {
            await Assertions.Expect(_inventoryPage.InventoryTitle).ToHaveTextAsync(title);
        }

        [Then("six inventory items should be displayed")]
        public async Task ThenSixInventoryItemsShouldBeDisplayed()
        {
            await Assertions.Expect(_inventoryPage.InventoryItems).ToHaveCountAsync(6);
        }

        [When("the user adds the Sauce Labs Backpack to the cart")]
        public async Task WhenTheUserAddsTheSauceLabsBackpackToTheCart()
        {
            await _inventoryPage.AddBackpackToCartAsync();
        }

        [Then("the cart badge should show {string}")]
        public async Task ThenTheCartBadgeShouldShow(string count)
        {
            await Assertions.Expect(_inventoryPage.CartBadge).ToHaveTextAsync(count);
        }

        [When("the user removes the Sauce Labs Backpack from the cart")]
        public async Task WhenTheUserRemovesTheSauceLabsBackpackFromTheCart()
        {
            await _inventoryPage.RemoveBackpackFromCartAsync();
        }

        [Then("the cart badge should not be visible")]
        public async Task ThenTheCartBadgeShouldNotBeVisible()
        {
            await Assertions.Expect(_inventoryPage.CartBadge).ToHaveCountAsync(0);
        }

        [When("the user sorts the inventory by {string}")]
        public async Task WhenTheUserSortsTheInventoryBy(string sortOption)
        {
            await _inventoryPage.SortAsync(sortOption);
        }

        [Then("the first inventory item should be {string}")]
        public async Task ThenTheFirstInventoryItemShouldBe(string itemName)
        {
            await Assertions.Expect(_inventoryPage.InventoryItems.First.Locator(".inventory_item_name"))
                .ToHaveTextAsync(itemName);
        }

        [When("the user opens the cart")]
        public async Task WhenTheUserOpensTheCart()
        {
            await _inventoryPage.OpenCartAsync();
        }

        [Then("the user should be redirected to the cart page")]
        public async Task ThenTheUserShouldBeRedirectedToTheCartPage()
        {
            await Assertions.Expect(_page).ToHaveURLAsync($"{TestSettings.BaseUrl.TrimEnd('/')}/cart.html");
        }

        [When("the user opens the menu and logs out")]
        public async Task WhenTheUserOpensTheMenuAndLogsOut()
        {
            await _inventoryPage.LogoutAsync();
        }

        [Then("the user should be redirected to the login page")]
        public async Task ThenTheUserShouldBeRedirectedToTheLoginPage()
        {
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.LoginUrl);
        }

        [Given("the user is on the inventory page")]
        public async Task GivenTheUserIsOnTheInventoryPage()
        {
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.ProductsUrl);
        }

}
}
