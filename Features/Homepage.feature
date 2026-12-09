Feature: Playwright homepage

Scenario: Open the getting started guide
  Given I open the Playwright homepage
  Then the page title contains "Playwright"
  Then the "Get Started" link points to "/docs/intro"
  When I click the "Get Started" link
  Then the page URL contains "intro"
