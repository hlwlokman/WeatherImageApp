using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using WeatherImageApp.Services;
using WeatherImageApp.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.Fonts;
using SixLabors.ImageSharp.PixelFormats;

namespace WeatherImageApp.Functions
{
    public class CreateWeatherImage
    {
        private readonly ILogger<CreateWeatherImage> _logger;
        private readonly IStorageService _storageService;
        private readonly HttpClient _httpClient;

        public CreateWeatherImage(
            ILogger<CreateWeatherImage> logger, 
            IStorageService storageService,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _storageService = storageService;
            _httpClient = httpClientFactory.CreateClient();
        }

        [Function("CreateWeatherImage")]
        public async Task Run([QueueTrigger("image-job-queue")] ImageJobMessage message)
        {
            _logger.LogInformation($"Creating image for: {message.StationName}");

            try
            {
                // Download random nature image
                string imageUrl = "https://source.unsplash.com/800x600/?nature,weather";
                byte[] imageBytes = await _httpClient.GetByteArrayAsync(imageUrl);

                // Load and edit image
                using var image = Image.Load<Rgba32>(imageBytes);
                
                // Add weather text overlay
                string weatherText = $"{message.StationName}\n" +
                                   $"{message.Temperature:F1}°C\n" +
                                   $"{message.Weather}";
                AddWeatherOverlay(image, weatherText);

                // Save to memory stream
                using var outputStream = new MemoryStream();
                await image.SaveAsJpegAsync(outputStream);
                outputStream.Position = 0;

                // Upload to blob storage
                string blobName = $"{message.JobId}/{message.Index:D3}.jpg";
                await _storageService.UploadImage(blobName, outputStream);

                // Update progress
                await _storageService.UpdateJobProgress(
                    message.JobId, 
                    message.Index + 1, 
                    message.Total, 
                    blobName);

                _logger.LogInformation($"Image created: {blobName}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating image for {message.StationName}: {ex.Message}");
            }
        }

        private void AddWeatherOverlay(Image<Rgba32> image, string text)
        {
            // Create semi-transparent black background
            image.Mutate(ctx => ctx.Fill(
                Color.ParseHex("#000000CC"),
                new RectangleF(10, 10, 420, 160)
            ));

            // Draw white text
            var font = SystemFonts.CreateFont("Arial", 36, FontStyle.Bold);
            var textOptions = new RichTextOptions(font)
            {
                Origin = new PointF(25, 25),
                WrappingLength = 390,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            image.Mutate(ctx => ctx.DrawText(textOptions, text, Color.White));
        }
    }
}