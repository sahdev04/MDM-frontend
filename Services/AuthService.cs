using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MDM.Models;
using Blazored.LocalStorage;

namespace MDM.Services
{
    public class AuthService
    {
        private readonly HttpClient _http; // HTTP client to make API requests
        private readonly ILocalStorageService _localStorage; // Service to access localStorage

        public AuthService(HttpClient http, ILocalStorageService localStorage)
        {
            _http = http;
            _localStorage = localStorage;
        }

        // Restore JWT token from localStorage (page refresh / restart).
        public async Task InitializeAsync()
        {
            var token = await _localStorage.GetItemAsStringAsync("authToken"); // Get token from localStorage

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token); // Set token in HTTP headers
            }
        }

        // Call login API (email + password).
        public async Task<(bool Success, string Message, string? Token, string? RefreshToken)> LoginAsync(LoginModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                return (false, "Email and Password are required.", null, null); // Validate required fields
            }

            try
            {
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/login", model); // Send login request

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Invalid credentials" : error, null, null); // Handle API errors
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>(); // Parse response

                if (result == null || string.IsNullOrEmpty(result.Token))
                {
                    return (false, "Login failed: Token missing in response.", null, null); // Check token presence
                }

                // Save tokens
                await SaveTokensAsync(result);

                return (true, "Login successful", result.Token, result.RefreshToken); // Return success
            }
            catch (Exception ex)
            {
                return (false, $"Error during login: {ex.Message}", null, null); // Handle exceptions
            }
        }

        // Call signup API.
        public async Task<(bool Success, string Message)> RegisterAsync(RegisterModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Password) ||
                string.IsNullOrWhiteSpace(model.Name))
            {
                return (false, "All fields are required."); // Validate required fields
            }

            try
            {
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/signup", model); // Send signup request

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Signup failed" : error); // Handle API errors
                }

                return (true, "Signup successful"); // Signup succeeded
            }
            catch (Exception ex)
            {
                return (false, $"Error during signup: {ex.Message}"); // Handle exceptions
            }
        }

        // OTP: Send OTP to user email.
        public async Task<(bool Success, string Message)> SendOtpAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email is required."); // Validate email

            try
            {
                // raw string bhejna hai (object nahi)
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/send-otp", email); // Send OTP request

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Failed to send OTP" : error); // Handle API errors
                }

                return (true, "OTP sent successfully."); // OTP sent successfully
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}"); // Handle exceptions
            }
        }

        /// OTP: Login using email + otp.
        public async Task<(bool Success, string Message, string? Token, string? RefreshToken)> LoginWithOtpAsync(string email, string otp)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp))
                return (false, "Email and OTP are required.", null, null); // Validate inputs

            try
            {
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/login-otp", new { email, otp }); // Send OTP login request

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Invalid OTP." : error, null, null); // Handle API errors
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>(); // Parse response

                if (result == null || string.IsNullOrEmpty(result.Token))
                {
                    return (false, "Login failed: Token missing in response.", null, null); // Check token presence
                }

                // Save tokens
                await SaveTokensAsync(result);

                return (true, "Login successful with OTP", result.Token, result.RefreshToken); // Return success
            }
            catch (Exception ex)
            {
                return (false, $"Error during OTP login: {ex.Message}", null, null); // Handle exceptions
            }
        }

        /// Send OTP for forget-password flow
        public async Task<(bool Success, string Message)> SendForgetPasswordOtpAsync(string email)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/forget-password", email); // Call forget-password API
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Failed to send OTP." : error); // Handle API errors
                }

                return (true, "OTP sent successfully."); // OTP sent successfully
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}"); // Handle exceptions
            }
        }

        // Reset password using OTP
        public async Task<(bool Success, string Message)> ResetPasswordAsync(string email, string otp, string newPassword)
        {
            var payload = new { Email = email, Otp = otp, NewPassword = newPassword }; // Prepare payload

            try
            {
                var response = await _http.PostAsJsonAsync("/api/UserAuthentication/reset-password", payload); // Call reset-password API

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return (false, string.IsNullOrWhiteSpace(error) ? "Reset failed." : error); // Handle API errors
                }

                return (true, "Password reset successful."); // Success
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}"); // Handle exceptions
            }
        }

        // Logout → clear token from localStorage and HttpClient.
        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken"); // Remove auth token
            await _localStorage.RemoveItemAsync("refreshToken"); // Remove refresh token
            _http.DefaultRequestHeaders.Authorization = null; // Clear HTTP header
        }

        /// Save token + refreshToken to localStorage and attach to HttpClient.
        private async Task SaveTokensAsync(LoginResponse result)
        {
            await _localStorage.SetItemAsStringAsync("authToken", result.Token); // Save token

            if (!string.IsNullOrEmpty(result.RefreshToken))
                await _localStorage.SetItemAsStringAsync("refreshToken", result.RefreshToken); // Save refresh token

            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Token); // Attach token to HTTP client
        }
    }

    // Expected response from login API.
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty; // JWT token
        public string RefreshToken { get; set; } = string.Empty; // Refresh token
        public string? UserName { get; set; } // Optional username
        public string? Email { get; set; } // Optional email
    }
}
