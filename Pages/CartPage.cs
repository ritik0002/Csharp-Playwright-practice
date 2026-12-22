using Microsoft.Playwright;

namespace TestProject1.Pages
{
    public class CartPage :BasePage
    {
        private ILocator cartItems;
        private ILocator backButton;
        private ILocator checkoutButton;
        //locators

        public CartPage(IPage page) : base(page)
        {
            cartItems = page.Locator(".cart_item");
            this.backButton = page.Locator("#continue-shopping");
            this.checkoutButton = page.Locator("#checkout");
        }

        //actions

        public ILocator GetCartItemById(string itemId)
        {
            return cartItems.Filter(new LocatorFilterOptions
            {
                Has = _page.Locator($"[data-test='{itemId}']")
            });
        }

        public async Task RemoveItemAsync(string itemId)
        {
            await GetCartItemById(itemId).Locator($"[data-test='{itemId}']").ClickAsync();
        }

        public async Task navigateToCheckoutPageAsync()
        {
           await checkoutButton.ClickAsync();
        }

        public async Task navigateBackToInventoryPage()
        {
            await backButton.ClickAsync();
        }
    }
}
