using Newtonsoft.Json.Linq;
using SoretechTest.Services.Abstruct;

namespace IpBlockerApi.Services
{


    public class IpLookupService : IIpLookupService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public IpLookupService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GetCountryCodeAsync(string ipAddress)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Add("User-Agent", "IpBlockerApi/1.0 (DotNet Core)");

                var response = await _httpClient.GetAsync($"https://ipapi.co/{ipAddress}/json/");

                // قراءة الرد من الموقع سواء كان ناجحاً أو فاشلاً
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
                // طباعة أي خطأ برمجي في الكونسول
                Console.WriteLine($"EXCEPTION: {ex.Message}");
            }

            return null;
        }
    }
}