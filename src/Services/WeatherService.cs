using System.Text.Json;
using WeatherImageApp.Models;

namespace WeatherImageApp.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private const string BuienradarUrl = "https://data.buienradar.nl/2.0/feed/json";

        public WeatherService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<List<WeatherStation>> GetWeatherStations(int count)
        {
            // Fetch data from Buienradar API
            var response = await _httpClient.GetStringAsync(BuienradarUrl);
            
            // Parse JSON response
            var options = new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            };
            var weatherData = JsonSerializer.Deserialize<BuienradarResponse>(response, options);

            if (weatherData?.Actual?.Stationmeasurements == null)
            {
                throw new InvalidOperationException("Failed to fetch weather data");
            }

            // Convert to our model and take requested count
            var stations = weatherData.Actual.Stationmeasurements
                .Take(count)
                .Select(s => new WeatherStation
                {
                    StationName = s.Stationname ?? "Unknown",
                    Temperature = s.Temperature,
                    WeatherDescription = s.Weatherdescription ?? "Unknown"
                })
                .ToList();

            return stations;
        }
    }
}