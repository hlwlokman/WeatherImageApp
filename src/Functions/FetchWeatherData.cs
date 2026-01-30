using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using WeatherImageApp.Services;
using WeatherImageApp.Models;

namespace WeatherImageApp.Functions
{
    public class FetchWeatherData
    {
        private readonly ILogger<FetchWeatherData> _logger;
        private readonly IWeatherService _weatherService;
        private readonly IStorageService _storageService;

        public FetchWeatherData(
            ILogger<FetchWeatherData> logger, 
            IWeatherService weatherService,
            IStorageService storageService)
        {
            _logger = logger;
            _weatherService = weatherService;
            _storageService = storageService;
        }

        [Function("FetchWeatherData")]
        public async Task Run([QueueTrigger("start-job-queue")] JobMessage message)
        {
            _logger.LogInformation($"Processing job: {message.JobId}");

            try
            {
                // Save initial status
                await _storageService.SaveJobStatus(message.JobId, "Processing", 0, 50);

                // Get weather data from API
                var stations = await _weatherService.GetWeatherStations(50);
                
                _logger.LogInformation($"Found {stations.Count} weather stations");

                // Update total count
                await _storageService.SaveJobStatus(message.JobId, "Processing", 0, stations.Count);

                // Send each station to image queue (fan-out pattern)
                int index = 0;
                foreach (var station in stations)
                {
                    var imageJob = new ImageJobMessage
                    {
                        JobId = message.JobId,
                        StationName = station.StationName,
                        Temperature = station.Temperature,
                        Weather = station.WeatherDescription,
                        Index = index,
                        Total = stations.Count
                    };

                    await _storageService.SendToImageQueue(imageJob);
                    index++;
                }

                _logger.LogInformation($"Created {stations.Count} image jobs for job {message.JobId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing job {message.JobId}: {ex.Message}");
                await _storageService.SaveJobStatus(message.JobId, "Failed", 0, 0);
            }
        }
    }
}