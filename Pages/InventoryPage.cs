using Microsoft.Playwright;

namespace TestProject1.Pages
{
    public class InventoryPage : BasePage
    {
        private readonly ILocator inventoryItems;
        private readonly ILocator inventoryTitle;
        private readonly ILocator sortSelect;
        private readonly ILocator cartLink;
        private readonly ILocator cartBadge;
        private readonly ILocator menuButton;
        private readonly ILocator logoutLink;

        public InventoryPage(IPage page) : base(page)
        {
            inventoryItems = _page.Locator(".inventory_item");
            inventoryTitle = _page.Locator(".title");
            sortSelect = _page.Locator("[data-test='product_sort_container']");
            cartLink = _page.Locator(".shopping_cart_link");
            cartBadge = _page.Locator(".shopping_cart_badge");
            menuButton = _page.Locator("#react-burger-menu-btn");
            logoutLink = _page.Locator("#logout_sidebar_link");
        }

        public ILocator InventoryItems => inventoryItems;
        public ILocator InventoryTitle => inventoryTitle;

        public async Task AddBackpackToCartAsync()
        {
            await _page.Locator("[data-test='add-to-cart-sauce-labs-backpack']").ClickAsync();
        }

        public async Task RemoveBackpackFromCartAsync()
        {
            await _page.Locator("[data-test='remove-sauce-labs-backpack']").ClickAsync();
        }

        public async Task<string> GetFirstItemNameAsync()
        {
            return await inventoryItems.First.Locator(".inventory_item_name").InnerTextAsync();
        }

        public async Task SortAsync(string sortOption)
        {
            await sortSelect.SelectOptionAsync(sortOption);
        }

        public async Task OpenCartAsync()
        {
            await cartLink.ClickAsync();
        }

        public async Task LogoutAsync()
        {
            await menuButton.ClickAsync();
            await logoutLink.ClickAsync();
        }

        public ILocator CartBadge => cartBadge;
    }
}
