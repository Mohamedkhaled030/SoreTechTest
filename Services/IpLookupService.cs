using Newtonsoft.Json.Linq;
using SoretechTest.Services.Abstruct;

namespace IpBlockerApi.Services
{
    /// <summary>
    /// Integrates with geolocation APIs to resolve IP addresses into country codes.
    /// </summary>
    public class IpLookupService : IIpLookupService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public IpLookupService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        /// <summary>
        /// Fetches the ISO country code for a given IP address.
        /// </summary>
        public async Task<string> GetCountryCodeAsync(string ipAddress)
        {
            try
            {
                // Required to prevent 403 Forbidden from public APIs
                _httpClient.DefaultRequestHeaders.Add("User-Agent", "IpBlockerApi/1.0 (DotNet Core)");

                var response = await _httpClient.GetAsync($"https://ipapi.co/{ipAddress}/json/");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var json = JObject.Parse(content);

                    if (json["error"] != null && json["error"].ToObject<bool>() == true)
                    {
                        Console.WriteLine($"IPAPI ERROR: {json["reason"]}");
                        return null;
                    }

                    return json["country_code"]?.ToString();
                }
                else
                {
                    Console.WriteLine($"HTTP ERROR {(int)response.StatusCode}: {content}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXCEPTION: {ex.Message}");
            }

            return null;
        }
    }
}