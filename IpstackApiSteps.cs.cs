using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace lab3.StepDefinitions
{
    [Binding]
    public class IpstackApiSteps
    {
        private RestClient _client = null!;
        private RestResponse _response = null!;

        [Given(@"the IPstack API base URL is ""(.*)""")]
        public void GivenTheIpstackApiBaseUrlIs(string baseUrl)
        {
            _client = new RestClient(new RestClientOptions(baseUrl));
        }

        [When(@"I send a GET request for IP ""(.*)"" without an access key")]
        public async Task WhenISendAGetRequestForIpWithoutAccessKey(string ipAddress)
        {
            var request = new RestRequest($"/{ipAddress}", Method.Get);
            _response = await _client.ExecuteAsync(request);
        }

        [When(@"I send a GET request for IP ""(.*)"" with access key ""(.*)""")]
        public async Task WhenISendAGetRequestForIpWithAccessKey(string ipAddress, string accessKey)
        {
            if (!string.IsNullOrWhiteSpace(accessKey) && accessKey != "YOUR_IPSTACK_API_KEY" && accessKey != "invalid_demo_key")
            {
                var apilayerClient = new RestClient(new RestClientOptions("https://api.apilayer.net/ipstack"));
                var apilayerRequest = new RestRequest($"/{ipAddress}", Method.Get);
                apilayerRequest.AddQueryParameter("access_key", accessKey);
                apilayerRequest.AddHeader("apikey", accessKey);
                _response = await apilayerClient.ExecuteAsync(apilayerRequest);
                return;
            }

            var request = new RestRequest($"/{ipAddress}", Method.Get);
            request.AddQueryParameter("access_key", accessKey);
            _response = await _client.ExecuteAsync(request);
        }

        [Then(@"the IPstack response status code should be (\d+)")]
        public void ThenTheIpstackResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(expectedStatusCode),
                $"Expected {expectedStatusCode}, but got {(int)_response.StatusCode}. Body: {_response.Content}");
        }

        [Then(@"the response should indicate failure with error code (\d+)")]
        public void ThenTheResponseShouldIndicateFailureWithErrorCode(int expectedErrorCode)
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty);

            using var doc = JsonDocument.Parse(_response.Content!);
            var root = doc.RootElement;

            Assert.That(root.TryGetProperty("success", out var successProp), Is.True,
                $"Expected 'success' property in response. Body: {_response.Content}");
            Assert.That(successProp.GetBoolean(), Is.False);

            Assert.That(root.TryGetProperty("error", out var errorProp), Is.True,
                $"Expected 'error' object in response. Body: {_response.Content}");
            Assert.That(errorProp.GetProperty("code").GetInt32(), Is.EqualTo(expectedErrorCode));
        }

        [Then(@"the response should be valid JSON")]
        public void ThenTheResponseShouldBeValidJson()
        {
            Assert.That(_response.Content, Is.Not.Null.And.Not.Empty);
            Assert.DoesNotThrow(() => JsonDocument.Parse(_response.Content!));
        }
    }
}