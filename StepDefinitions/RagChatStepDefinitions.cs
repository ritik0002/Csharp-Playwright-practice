using Microsoft.Playwright;
using Reqnroll;
using TestProject1.Pages;

namespace TestProject1.StepDefinitions
{
    [Binding]
    public class RagChatStepDefinitions
    {
        private readonly RagChatPage _ragPage;

        public RagChatStepDefinitions(ScenarioContext scenarioContext)
        {
            var page = scenarioContext.Get<IPage>("Page");
            _ragPage = new RagChatPage(page);
        }

        [Given("the user is on the RAG chat page")]
        public Task GivenTheUserIsOnTheRagChatPage() => _ragPage.NavigateAsync();

        [When("the user sends the message {string}")]
        public async Task WhenTheUserSendsTheMessage(string message)
        {
            await _ragPage.AskQuestion(message);
        }

        [Given("the user has received a response to {string}")]
        public async Task GivenTheUserHasReceivedAResponseTo(string previousMessage)
        {
            await _ragPage.AskQuestion(previousMessage);
            await Assertions.Expect(_ragPage.LatestAnswer).ToBeVisibleAsync();
        }

        [When("the user sends the follow-up message {string}")]
        public async Task WhenTheUserSendsTheFollowUpMessage(string message)
        {
            await _ragPage.AskQuestion(message);
        }

        [Then("the chat should display a response containing {string}")]
        public async Task ThenTheChatShouldDisplayAResponseContaining(string expectedText)
        {
            await Assertions.Expect(_ragPage.LatestAnswer).ToContainTextAsync(expectedText);
        }

        [Then("the response should include at least one source citation")]
        public async Task ThenTheResponseShouldIncludeAtLeastOneSourceCitation()
        {
            await Assertions.Expect(_ragPage.LatestSourceCitation).ToBeVisibleAsync();
        }

        [Then("the chat should display a new response mentioning digital items")]
        public async Task ThenTheChatShouldDisplayANewResponseMentioningDigitalItems()
        {
            await Assertions.Expect(_ragPage.LatestAnswer).ToContainTextAsync("digital", new() { IgnoreCase = true });
        }

        [Then("the chat should say it could not find the answer in the available documents")]
        public async Task ThenTheChatShouldSayItCouldNotFindTheAnswerInTheAvailableDocuments()
        {
            await Assertions.Expect(_ragPage.LatestAnswer)
                .ToContainTextAsync("could not find", new() { IgnoreCase = true });
        }
    }
}
