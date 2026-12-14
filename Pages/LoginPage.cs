
using Microsoft.Playwright;
using TestProject1.Utilities;

namespace TestProject1.Pages
{
    public class LoginPage : BasePage
    {
        private readonly ILocator username;
        private readonly ILocator password;
        private readonly ILocator loginButton;
        private readonly ILocator errorMessage;

        public ILocator ErrorMessage => errorMessage;

        public LoginPage(IPage page) : base(page)
        {
            username = _page.Locator("#user-name");
            password = _page.Locator("#password");
            loginButton = _page.Locator("#login-button");
            errorMessage = _page.Locator("[data-test='error']");
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync(TestSettings.LoginUrl);
        }

        public async Task EnterUsernameAsync(string user)
        {
            await username.FillAsync(user);
        }

        public async Task EnterPasswordAsync(string pass)
        {
            await password.FillAsync(pass);
        }

        public async Task ClickLoginButtonAsync()
        {
            await loginButton.ClickAsync();
        }

        public async Task LoginAsync(string user, string pass)
        {
            await EnterUsernameAsync(user);
            await EnterPasswordAsync(pass);
            await ClickLoginButtonAsync();
        }

    }
}
