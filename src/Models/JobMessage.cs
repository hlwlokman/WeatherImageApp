namespace WeatherImageApp.Models
{
    /// <summary>
    /// Message sent to start-job-queue
    /// </summary>
    public class JobMessage
    {
        public string JobId { get; set; } = string.Empty;
    }
}