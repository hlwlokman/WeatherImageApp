using WeatherImageApp.Models;

namespace WeatherImageApp.Services
{
    /// <summary>
    /// Interface for Azure Storage operations
    /// </summary>
    public interface IStorageService
    {
        // Queue operations
        Task SendToStartQueue(string jobId);
        Task SendToImageQueue(ImageJobMessage message);

        // Table operations
        Task SaveJobStatus(string jobId, string status, int completed, int total);
        Task<JobStatus?> GetJobStatus(string jobId);
        Task UpdateJobProgress(string jobId, int completed, int total, string blobName);

        // Blob operations
        Task UploadImage(string blobName, Stream content);
        Task<List<string>> GetJobImages(string jobId);
    }
}