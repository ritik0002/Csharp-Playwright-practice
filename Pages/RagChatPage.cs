using Microsoft.Playwright;

namespace TestProject1.Pages
{
    public class RagChatPage : BasePage
    {
        public ILocator QuestionInput;
        public ILocator AskButton;
        public ILocator LatestAnswer;
        public ILocator LatestSourceCitation;

        public RagChatPage(IPage page) : base(page)
        {
            QuestionInput = _page.Locator("#question");
            AskButton = _page.GetByRole(AriaRole.Button, new() { Name = "Ask" });
            LatestAnswer = _page.Locator(".message.assistant").Last;
            LatestSourceCitation = LatestAnswer.Locator(".sources");
        }

        public Task NavigateAsync() => _page.GotoAsync("http://localhost:5080");

        public async Task AskQuestion(string question)
        {
            await QuestionInput.FillAsync(question);
            var response = await _page.RunAndWaitForResponseAsync(
                () => AskButton.ClickAsync(),
                response => response.Url.EndsWith("/api/chat", StringComparison.Ordinal)
                    && response.Request.Method == "POST",
                new() { Timeout = 300_000 });

            if (!response.Ok)
            {
                throw new InvalidOperationException(
                    $"Chat API returned HTTP {(int)response.Status}: {await response.TextAsync()}");
            }
        }

        public async Task<string> GetLatestAnswerAsync()
        {
            return await LatestAnswer.InnerTextAsync();
        }
    }
}
