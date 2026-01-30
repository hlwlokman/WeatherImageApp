using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using WeatherImageApp.Services;

namespace WeatherImageApp.Functions
{
    public class GetJobImages
    {
        private readonly ILogger<GetJobImages> _logger;
        private readonly IStorageService _storageService;

        public GetJobImages(ILogger<GetJobImages> logger, IStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }

        [Function("GetJobImages")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("Getting job images");

            // Get jobId from query string
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            string jobId = query["jobId"];

            if (string.IsNullOrEmpty(jobId))
            {
                return new BadRequestObjectResult(new 
                { 
                    error = "jobId parameter is required",
                    example = "/api/GetJobImages?jobId=your-job-id-here"
                });
            }

            try
            {
                // Check if job exists
                var status = await _storageService.GetJobStatus(jobId);
                if (status == null)
                {
                    return new NotFoundObjectResult(new { error = $"Job '{jobId}' not found" });
                }

                // Get all image URLs
                var imageUrls = await _storageService.GetJobImages(jobId);

                return new OkObjectResult(new
                {
                    jobId = jobId,
                    status = status.Status,
                    imageCount = imageUrls.Count,
                    images = imageUrls
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting job images: {ex.Message}");
                return new ObjectResult(new { error = "Internal server error" }) { StatusCode = 500 };
            }
        }
    }
}