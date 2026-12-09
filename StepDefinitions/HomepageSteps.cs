using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

namespace TestProject1.StepDefinitions;

[Binding]
public sealed class HomepageSteps
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;

    [BeforeScenario]
    public async Task StartBrowser()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = Environment.GetEnvironmentVariable("PWDEBUG") != "1"
        });
        _page = await _browser.NewPageAsync();
    }

    [AfterScenario]
    public async Task StopBrowser()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }

    [Given("I open the Playwright homepage")]
    public async Task GivenIOpenThePlaywrightHomepage()
    {
        await Page.GotoAsync("https://playwright.dev");
    }

    [Then("the page title contains {string}")]
    public async Task ThenThePageTitleContains(string text)
    {
        Assert.That(await Page.TitleAsync(), Does.Contain(text));
    }

    [Then("the {string} link points to {string}")]
    public async Task ThenTheLinkPointsTo(string linkText, string expectedHref)
    {
        var href = await Page.GetByText(linkText).GetAttributeAsync("href");
        Assert.That(href, Is.EqualTo(expectedHref));
    }

    [When("I click the {string} link")]
    public async Task WhenIClickTheLink(string linkText)
    {
        await Page.GetByText(linkText).ClickAsync();
    }

    [Then("the page URL contains {string}")]
    public void ThenThePageUrlContains(string text)
    {
        Assert.That(Page.Url, Does.Contain(text));
    }

    private IPage Page => _page ?? throw new InvalidOperationException("The browser page has not been initialized.");
}
