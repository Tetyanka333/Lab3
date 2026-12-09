using System.Text.Json.Serialization;

namespace lab3.Models
{
    public class AuthRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        [JsonPropertyName("token")]
        public string? Token { get; set; }
    }

    public class BookingDates
    {
        [JsonPropertyName("checkin")]
        public string Checkin { get; set; } = string.Empty;

        [JsonPropertyName("checkout")]
        public string Checkout { get; set; } = string.Empty;
    }

    public class Booking
    {
        [JsonPropertyName("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonPropertyName("lastname")]
        public string Lastname { get; set; } = string.Empty;

        [JsonPropertyName("totalprice")]
        public int Totalprice { get; set; }

        [JsonPropertyName("depositpaid")]
        public bool Depositpaid { get; set; }

        [JsonPropertyName("bookingdates")]
        public BookingDates Bookingdates { get; set; } = new();

        [JsonPropertyName("additionalneeds")]
        public string Additionalneeds { get; set; } = string.Empty;
    }

    public class CreateBookingResponse
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }

        [JsonPropertyName("booking")]
        public Booking? Booking { get; set; }
    }
}