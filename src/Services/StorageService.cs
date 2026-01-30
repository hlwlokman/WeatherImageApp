using Azure.Storage.Queues;
using Azure.Storage.Blobs;
using Azure.Data.Tables;
using System.Text.Json;
using WeatherImageApp.Models;

namespace WeatherImageApp.Services
{
    public class StorageService : IStorageService
    {
        private readonly string _connectionString;

        public StorageService()
        {
            _connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage") 
                ?? throw new InvalidOperationException("AzureWebJobsStorage not configured");
        }

        // ===== QUEUE OPERATIONS =====

        public async Task SendToStartQueue(string jobId)
        {
            var queueClient = new QueueClient(_connectionString, "start-job-queue");
            await queueClient.CreateIfNotExistsAsync();

            var message = new JobMessage { JobId = jobId };
            string messageText = JsonSerializer.Serialize(message);
            await queueClient.SendMessageAsync(messageText);
        }

        public async Task SendToImageQueue(ImageJobMessage message)
        {
            var queueClient = new QueueClient(_connectionString, "image-job-queue");
            await queueClient.CreateIfNotExistsAsync();

            string messageText = JsonSerializer.Serialize(message);
            await queueClient.SendMessageAsync(messageText);
        }

        // ===== TABLE OPERATIONS =====

        public async Task SaveJobStatus(string jobId, string status, int completed, int total)
        {
            var tableClient = new TableClient(_connectionString, "JobStatus");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("Job", jobId)
            {
                { "Status", status },
                { "Completed", completed },
                { "Total", total },
                { "UpdatedAt", DateTime.UtcNow }
            };

            await tableClient.UpsertEntityAsync(entity);
        }

        public async Task<JobStatus?> GetJobStatus(string jobId)
        {
            try
            {
                var tableClient = new TableClient(_connectionString, "JobStatus");
                var entity = await tableClient.GetEntityAsync<TableEntity>("Job", jobId);

                return new JobStatus
                {
                    Status = entity.Value["Status"].ToString() ?? "Unknown",
                    Completed = (int)entity.Value["Completed"],
                    Total = (int)entity.Value["Total"],
                    UpdatedAt = entity.Value["UpdatedAt"] != null 
                        ? (DateTime)entity.Value["UpdatedAt"] 
                        : DateTime.UtcNow
                };
            }
            catch (Azure.RequestFailedException)
            {
                return null;
            }
        }

        public async Task UpdateJobProgress(string jobId, int completed, int total, string blobName)
        {
            // Update job status
            var statusTable = new TableClient(_connectionString, "JobStatus");
            var entity = await statusTable.GetEntityAsync<TableEntity>("Job", jobId);
            
            entity.Value["Completed"] = completed;
            entity.Value["UpdatedAt"] = DateTime.UtcNow;

            if (completed >= total)
            {
                entity.Value["Status"] = "Completed";
            }

            await statusTable.UpdateEntityAsync(entity.Value, entity.Value.ETag);

            // Save image reference
            var imagesTable = new TableClient(_connectionString, "JobImages");
            await imagesTable.CreateIfNotExistsAsync();

            var imageEntity = new TableEntity(jobId, Guid.NewGuid().ToString())
            {
                { "BlobName", blobName },
                { "CreatedAt", DateTime.UtcNow }
            };

            await imagesTable.AddEntityAsync(imageEntity);
        }

        // ===== BLOB OPERATIONS =====

        public async Task UploadImage(string blobName, Stream content)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient("weather-images");
            await containerClient.CreateIfNotExistsAsync();
            await containerClient.SetAccessPolicyAsync(Azure.Storage.Blobs.Models.PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, overwrite: true);
        }

        public async Task<List<string>> GetJobImages(string jobId)
        {
            var imagesTable = new TableClient(_connectionString, "JobImages");
            var images = imagesTable.QueryAsync<TableEntity>(e => e.PartitionKey == jobId);

            var imageUrls = new List<string>();
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient("weather-images");

            await foreach (var image in images)
            {
                string blobName = image["BlobName"].ToString() ?? "";
                if (!string.IsNullOrEmpty(blobName))
                {
                    var blobClient = containerClient.GetBlobClient(blobName);
                    imageUrls.Add(blobClient.Uri.ToString());
                }
            }

            return imageUrls.OrderBy(x => x).ToList();
        }
    }
}