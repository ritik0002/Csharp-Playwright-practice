Feature: Login

    Scenario Outline: Successful login with valid credentials
        Given the user is on the login page
        When the user enters username "<username>" and password "<password>"
        And the user clicks the login button
        Then the user should be redirected to the products page

        Examples:
            | username      | password     |
            | standard_user | secret_sauce |

    Scenario Outline: Login with invalid credentials
        Given the user is on the login page
        When the user enters username "<username>" and password "<password>"
        And the user clicks the login button
        Then an error message should be displayed
        And the user should remain on the login page

        Examples:
            | username    | password      |
            | invalid_user | wrong_password |
            | standard_user | wrong_password |
