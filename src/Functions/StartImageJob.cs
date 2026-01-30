using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using WeatherImageApp.Services;
using WeatherImageApp.Models;

namespace WeatherImageApp.Functions
{
    public class StartImageJob
    {
        private readonly ILogger<StartImageJob> _logger;
        private readonly IStorageService _storageService;

        public StartImageJob(ILogger<StartImageJob> logger, IStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }

        [Function("StartImageJob")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Starting new image job");

            // Generate unique job ID
            string jobId = Guid.NewGuid().ToString();

            // Send message to start queue
            await _storageService.SendToStartQueue(jobId);

            _logger.LogInformation($"Job created with ID: {jobId}");

            // Return job ID immediately
            var baseUrl = $"https://{req.Url.Host}";
            return new OkObjectResult(new
            {
                jobId = jobId,
                message = "Job started successfully. Images will be ready in 2-3 minutes.",
                statusUrl = $"{baseUrl}/api/GetJobStatus?jobId={jobId}",
                imagesUrl = $"{baseUrl}/api/GetJobImages?jobId={jobId}"
            });
        }
    }
}