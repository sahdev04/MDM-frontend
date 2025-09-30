using System;
using System.Text.Json.Serialization;

namespace MDM.Models
{
    public class Device
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("deviceName")]
        public string DeviceName { get; set; } = string.Empty;

        [JsonPropertyName("requestedTime")]
        public DateTime? RequestedTime { get; set; }   //  Nullable

        [JsonPropertyName("enrolledTime")]
        public DateTime? EnrolledTime { get; set; }   // Nullable

        [JsonPropertyName("status")]
        public string Status { get; set; } = "Pending";

        [JsonPropertyName("enrollmentType")]
        public string EnrollmentType { get; set; } = string.Empty;
    }
}
