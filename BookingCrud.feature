Feature: Restful-Booker CRUD API Testing
  As a QA Automation Engineer
  I want to test Create, Read, Update, and Delete operations on Restful-Booker API
  So that I can verify the API works according to specification

  Background:
    Given the Restful-Booker base URL is "https://restful-booker.herokuapp.com"

  @create
  Scenario: Create a new booking
    Given I prepare a booking payload for "Ivan" "Petrenko" with price 250
    When I send a POST request to "/booking"
    Then the booking response status code should be 200
    And the response should return a valid booking ID
    And the created booking should have firstname "Ivan" and lastname "Petrenko"

  @read
  Scenario: Read an existing booking by ID
    Given an existing booking in the system for "Olena" "Kovalenko"
    When I send a GET request to fetch the booking by ID
    Then the booking response status code should be 200
    And the fetched booking should have firstname "Olena" and lastname "Kovalenko"

  @update
  Scenario: Update an existing booking
    Given I am authorized with username "admin" and password "password123"
    And an existing booking in the system for "Taras" "Shevchenko"
    When I send a PUT request to update the booking firstname to "Andrii" and price to 400
    Then the booking response status code should be 200
    And the fetched booking should have firstname "Andrii" and price 400

  @delete
  Scenario: Delete an existing booking
    Given I am authorized with username "admin" and password "password123"
    And an existing booking in the system for "Mykola" "Bondar"
    When I send a DELETE request for the booking
    Then the booking response status code should be 201
    When I send a GET request to fetch the booking by ID
    Then the booking response status code should be 404