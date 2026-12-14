
using Microsoft.Playwright;
using Reqnroll;

namespace TestProject1.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;

        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();

            // Share the page with other classes
            _scenarioContext["Page"] = _page;
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            try
            {
                if (_scenarioContext.TestError is not null && !_page.IsClosed)
                {
                    var screenshotDirectory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                    Directory.CreateDirectory(screenshotDirectory);

                    var scenarioName = new string(_scenarioContext.ScenarioInfo.Title
                        .Select(character => char.IsLetterOrDigit(character) ? character : '_')
                        .ToArray());
                    var screenshotPath = Path.Combine(
                        screenshotDirectory,
                        $"{scenarioName}_{DateTime.UtcNow:yyyyMMdd_HHmmssfff}_{Guid.NewGuid():N}.png");

                    await _page.ScreenshotAsync(new PageScreenshotOptions
                    {
                        Path = screenshotPath,
                        FullPage = true
                    });
                    TestContext.AddTestAttachment(screenshotPath, "Screenshot captured when scenario failed");
                }
            }
            finally
            {
                await _context.CloseAsync();
                await _browser.CloseAsync();
                _playwright.Dispose();
            }
        }
    }
}
