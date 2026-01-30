namespace WeatherImageApp.Models
{
    /// <summary>
    /// Message sent to image-job-queue for each weather station
    /// </summary>
    public class ImageJobMessage
    {
        public string JobId { get; set; } = string.Empty;
        public string StationName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string Weather { get; set; } = string.Empty;
        public int Index { get; set; }
        public int Total { get; set; }
    }
}