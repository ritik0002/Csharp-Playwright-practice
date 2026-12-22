Feature: RAG Chat

Background:
    Given the user is on the RAG chat page

Scenario: User asks a question answerable by the knowledge base
    When the user sends the message "What is our refund policy?"
    Then the chat should display a response containing "30 days"
    And the response should include at least one source citation

Scenario: User asks a follow-up question
    Given the user has received a response to "What is our refund policy?"
    When the user sends the follow-up message "Does that apply to digital items?"
    Then the chat should display a new response mentioning digital items

Scenario: User asks a question outside the knowledge base
    When the user sends the message "What is the weather on Mars today?"
    Then the chat should say it could not find the answer in the available documents