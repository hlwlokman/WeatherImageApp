using WeatherImageApp.Models;

namespace WeatherImageApp.Services
{
    /// <summary>
    /// Interface for weather data operations
    /// </summary>
    public interface IWeatherService
    {
        Task<List<WeatherStation>> GetWeatherStations(int count);
    }
}