using System.Net;
using System.Text.Json;
using lab3.Models;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace lab3.StepDefinitions
{
    [Binding]
    public class BookingCrudSteps
    {
        private RestClient _client = null!;
        private RestResponse _lastResponse = null!;
        private Booking _bookingPayload = null!;
        private int _bookingId;
        private string? _authToken;

        [Given(@"the Restful-Booker base URL is ""(.*)""")]
        public void GivenTheRestfulBookerBaseUrlIs(string baseUrl)
        {
            var options = new RestClientOptions(baseUrl);
            _client = new RestClient(options);
        }

        [Given(@"I prepare a booking payload for ""(.*)"" ""(.*)"" with price (\d+)")]
        public void GivenIPrepareABookingPayload(string firstName, string lastName, int price)
        {
            _bookingPayload = new Booking
            {
                Firstname = firstName,
                Lastname = lastName,
                Totalprice = price,
                Depositpaid = true,
                Bookingdates = new BookingDates
                {
                    Checkin = "2026-12-01",
                    Checkout = "2026-12-10"
                },
                Additionalneeds = "Breakfast"
            };
        }

        [When(@"I send a POST request to ""(.*)""")]
        public async Task WhenISendAPostRequestTo(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(_bookingPayload);

            _lastResponse = await _client.ExecuteAsync(request);

            if (_lastResponse.IsSuccessful && !string.IsNullOrEmpty(_lastResponse.Content))
            {
                var created = JsonSerializer.Deserialize<CreateBookingResponse>(_lastResponse.Content);
                if (created != null)
                {
                    _bookingId = created.BookingId;
                }
            }
        }

        [Given(@"an existing booking in the system for ""(.*)"" ""(.*)""")]
        public async Task GivenAnExistingBookingInTheSystem(string firstName, string lastName)
        {
            GivenIPrepareABookingPayload(firstName, lastName, 180);
            await WhenISendAPostRequestTo("/booking");
            Assert.That(_lastResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to create prerequisite booking.");
            Assert.That(_bookingId, Is.GreaterThan(0));
        }

        [Given(@"I am authorized with username ""(.*)"" and password ""(.*)""")]
        public async Task GivenIAmAuthorized(string username, string password)
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddJsonBody(new AuthRequest
            {
                Username = username,
                Password = password
            });

            var authResponse = await _client.ExecuteAsync(request);
            Assert.That(authResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed.");

            var parsed = JsonSerializer.Deserialize<AuthResponse>(authResponse.Content!);
            _authToken = parsed?.Token;
            Assert.That(_authToken, Is.Not.Null.And.Not.Empty);
        }

        [When(@"I send a GET request to fetch the booking by ID")]
        public async Task WhenISendAGetRequestToFetchTheBookingById()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");

            _lastResponse = await _client.ExecuteAsync(request);
        }

        [When(@"I send a PUT request to update the booking firstname to ""(.*)"" and price to (\d+)")]
        public async Task WhenISendAPutRequestToUpdateTheBooking(string newFirstName, int newPrice)
        {
            _bookingPayload.Firstname = newFirstName;
            _bookingPayload.Totalprice = newPrice;

            var request = new RestRequest($"/booking/{_bookingId}", Method.Put);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={_authToken}");
            request.AddJsonBody(_bookingPayload);

            _lastResponse = await _client.ExecuteAsync(request);
        }

        [When(@"I send a DELETE request for the booking")]
        public async Task WhenISendADeleteRequestForTheBooking()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={_authToken}");

            _lastResponse = await _client.ExecuteAsync(request);
        }

        [Then(@"the booking response status code should be (\d+)")]
        public void ThenTheBookingResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            Assert.That((int)_lastResponse.StatusCode, Is.EqualTo(expectedStatusCode),
                $"Expected {expectedStatusCode}, but got {(int)_lastResponse.StatusCode}. Body: {_lastResponse.Content}");
        }

        [Then(@"the response should return a valid booking ID")]
        public void ThenTheResponseShouldReturnAValidBookingId()
        {
            Assert.That(_bookingId, Is.GreaterThan(0));
        }

        [Then(@"the created booking should have firstname ""(.*)"" and lastname ""(.*)""")]
        public void ThenTheCreatedBookingShouldHave(string expectedFirst, string expectedLast)
        {
            var created = JsonSerializer.Deserialize<CreateBookingResponse>(_lastResponse.Content!);
            Assert.That(created?.Booking, Is.Not.Null);
            Assert.That(created!.Booking!.Firstname, Is.EqualTo(expectedFirst));
            Assert.That(created.Booking.Lastname, Is.EqualTo(expectedLast));
        }

        [Then(@"the fetched booking should have firstname ""(.*)"" and lastname ""(.*)""")]
        public void ThenTheFetchedBookingShouldHaveNames(string expectedFirst, string expectedLast)
        {
            var booking = JsonSerializer.Deserialize<Booking>(_lastResponse.Content!);
            Assert.That(booking, Is.Not.Null);
            Assert.That(booking!.Firstname, Is.EqualTo(expectedFirst));
            Assert.That(booking.Lastname, Is.EqualTo(expectedLast));
        }

        [Then(@"the fetched booking should have firstname ""(.*)"" and price (\d+)")]
        public void ThenTheFetchedBookingShouldHaveNameAndPrice(string expectedFirst, int expectedPrice)
        {
            var booking = JsonSerializer.Deserialize<Booking>(_lastResponse.Content!);
            Assert.That(booking, Is.Not.Null);
            Assert.That(booking!.Firstname, Is.EqualTo(expectedFirst));
            Assert.That(booking.Totalprice, Is.EqualTo(expectedPrice));
        }
    }
}