using Microsoft.Playwright;
using Reqnroll;
using System;
using System.Diagnostics.CodeAnalysis;
using TestProject1.Pages;

namespace TestProject1.StepDefinitions
{
    [Binding]
    public class CartStepDefinitions
    {
    
            private readonly IPage _page;
            private readonly CartPage _cartPage;

            public CartStepDefinitions(ScenarioContext scenarioContext)
            {
                _page = scenarioContext.Get<IPage>("Page");
                _cartPage = new CartPage(_page);
            }



            [Then("the cart page should display {string}")]
            public async Task ThenTheCartPageShouldDisplay(string itemId)
            {
                await Assertions.Expect(_cartPage.GetCartItemById(itemId)).ToBeVisibleAsync();
                await Assertions.Expect(_page).ToHaveURLAsync("https://www.saucedemo.com/cart.html");
           
            }
    }
}
