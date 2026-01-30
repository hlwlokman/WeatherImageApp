using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using WeatherImageApp.Services;

namespace WeatherImageApp.Functions
{
    public class GetJobStatus
    {
        private readonly ILogger<GetJobStatus> _logger;
        private readonly IStorageService _storageService;

        public GetJobStatus(ILogger<GetJobStatus> logger, IStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }

        [Function("GetJobStatus")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("Getting job status");

            // Get jobId from query string
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            string jobId = query["jobId"];

            if (string.IsNullOrEmpty(jobId))
            {
                return new BadRequestObjectResult(new 
                { 
                    error = "jobId parameter is required",
                    example = "/api/GetJobStatus?jobId=your-job-id-here"
                });
            }

            try
            {
                var status = await _storageService.GetJobStatus(jobId);

                if (status == null)
                {
                    return new NotFoundObjectResult(new { error = $"Job '{jobId}' not found" });
                }

                return new OkObjectResult(new
                {
                    jobId = jobId,
                    status = status.Status,
                    completed = status.Completed,
                    total = status.Total,
                    progress = status.Total > 0 ? $"{(status.Completed * 100 / status.Total)}%" : "0%",
                    updatedAt = status.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting job status: {ex.Message}");
                return new ObjectResult(new { error = "Internal server error" }) { StatusCode = 500 };
            }
        }
    }
}