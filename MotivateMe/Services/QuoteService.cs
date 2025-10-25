using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using MotivateMe.Models;
using System.Net.Cache;
using System.Text.Json;

namespace MotivateMe.Services
{
    public class QuoteService
    {
        private readonly HttpClient _httpClient;
        //This is the object that sends HTTP requests(GET, POST, etc.) over the internet.
        //readonly means it can only be set in the constructor, ensuring safety.

        private readonly IMemoryCache _cache;
        private readonly string _unsplashAccessKey;
        public QuoteService(HttpClient httpClient, IMemoryCache cache, IConfiguration config) 
        {
            _httpClient = httpClient;
            _cache = cache;
            _unsplashAccessKey = config["Unsplash:AccessKey"];
        }
        // Dependency Injection: Instead of creating HttpClient manually in the class, ASP.NET Core gives it to us
        // automatically when we register it in Program.cs with builder.Services.AddHttpClient<QuoteService>();
        // This makes it reusable and avoids creating too many HttpClient objects (which is a common performance
        // mistake).


        public async Task<Quote?> GerRandomQuoteAsync() 
        {
           
            try
            {
                var response = await _httpClient.GetAsync("https://zenquotes.io/api/random");

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    // special case: return null or throw custom exception
                    return null;
                }

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var quotes = JsonSerializer.Deserialize<List<Quote>>(json);

                return quotes?.FirstOrDefault();
            }
            catch
            {
                return null;
            }

        }

        public async Task<string?> GetDailyBackgroundAsync()
        {
            return await _cache.GetOrCreateAsync("DailyBackground", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);

                try
                {
                    var url = $"https://api.unsplash.com/photos/random?query=beautiful places&orientation=landscape";
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("Authorization", $"Client-ID {_unsplashAccessKey}");

                    var response = await _httpClient.SendAsync(request);

                    if (!response.IsSuccessStatusCode)
                    {
                        // fallback to picsum if Unsplash API fails
                        int seed = DateTime.UtcNow.DayOfYear;
                        return $"https://picsum.photos/1600/900?random={seed}";
                    }

                    var json = await response.Content.ReadAsStringAsync();

                    // Unsplash random photo response includes "urls" object
                    using var doc = JsonDocument.Parse(json);
                    string imageUrl = doc.RootElement
                        .GetProperty("urls")
                        .GetProperty("regular")
                        .GetString();

                    return imageUrl;
                }
                catch
                {
                    // fallback in case of exception
                    int seed = DateTime.UtcNow.DayOfYear;
                    return $"https://picsum.photos/1600/900?random={seed}";
                }
            });
        }


    }
}
