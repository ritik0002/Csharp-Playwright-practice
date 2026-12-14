using Microsoft.Extensions.Configuration;

namespace TestProject1.Utilities
{
    public static class TestSettings
    {
        private static readonly IConfiguration Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        public static string BaseUrl => Configuration["TestSettings:BaseUrl"]
            ?? throw new InvalidOperationException("TestSettings:BaseUrl is missing from appsettings.json.");

        public static string LoginUrl => $"{BaseUrl.TrimEnd('/')}/";

        public static string ProductsUrl => $"{BaseUrl.TrimEnd('/')}/inventory.html";
    }
}
