using Microsoft.Playwright;

namespace TestProject1.Pages
{
    public class BasePage
    {
        protected readonly IPage _page;

        public BasePage(IPage page)
        {
            _page = page;
        }
    }
}