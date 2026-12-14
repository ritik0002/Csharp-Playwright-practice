using Microsoft.Playwright;
using Reqnroll;
using TestProject1.Pages;
using TestProject1.Utilities;

namespace TestProject1.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly IPage _page;
        private readonly LoginPage _loginPage;

        public LoginStepDefinitions(ScenarioContext scenarioContext)
        {
            _page = scenarioContext.Get<IPage>("Page");
            _loginPage = new LoginPage(_page);
        }

        [Given("the user is on the login page")]
        public async Task GivenTheUserIsOnTheLoginPage()
        {
            await _loginPage.NavigateAsync();
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.LoginUrl);
        }

        [When("the user enters username {string} and password {string}")]
        public async Task WhenTheUserEntersCredentials(string username, string password)
        {
            await _loginPage.EnterUsernameAsync(username);
            await _loginPage.EnterPasswordAsync(password);
        }

        [When("the user clicks the login button")]
        public async Task WhenTheUserClicksTheLoginButton()
        {
            await _loginPage.ClickLoginButtonAsync();
        }

        [Then("the user should be redirected to the products page")]
        public async Task ThenTheUserShouldBeRedirectedToTheProductsPage()
        {
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.ProductsUrl);
        }

        [Then("an error message should be displayed")]
        public async Task ThenAnErrorMessageShouldBeDisplayed()
        {
            await Assertions.Expect(_loginPage.ErrorMessage).ToBeVisibleAsync();
        }

        [Then("the user should remain on the login page")]
        public async Task ThenTheUserShouldRemainOnTheLoginPage()
        {
            await Assertions.Expect(_page).ToHaveURLAsync(TestSettings.LoginUrl);
        }
    }
}
