Feature: Public API Testing - IPstack (APILayer Marketplace)
  As an API consumer
  I want to test the IPstack geolocation API from the APILayer catalog
  So that I can verify API responses and error handling for missing or invalid access keys

  Background:
    Given the IPstack API base URL is "https://api.ipstack.com"

  @publicapi @ipstack @negative
  Scenario: Request IP lookup without access key returns error
    When I send a GET request for IP "8.8.8.8" without an access key
    Then the IPstack response status code should be 401
    And the response should indicate failure with error code 101

  @publicapi @ipstack @negative
  Scenario: Request IP lookup with invalid access key returns error
    When I send a GET request for IP "1.1.1.1" with access key "invalid_demo_key"
    Then the IPstack response status code should be 401
    And the response should indicate failure with error code 101

  @publicapi @ipstack @positive
  Scenario: Request IP lookup with custom access key
    When I send a GET request for IP "8.8.8.8" with access key "46192fcf3a51b682363ca26c823672b6"
    Then the IPstack response status code should be 200
    And the response should be valid JSON