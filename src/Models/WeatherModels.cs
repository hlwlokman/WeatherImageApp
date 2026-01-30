namespace WeatherImageApp.Models
{
    /// <summary>
    /// Weather station data
    /// </summary>
    public class WeatherStation
    {
        public string StationName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string WeatherDescription { get; set; } = string.Empty;
    }

    /// <summary>
    /// Job status information
    /// </summary>
    public class JobStatus
    {
        public string Status { get; set; } = string.Empty;
        public int Completed { get; set; }
        public int Total { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Buienradar API response structure
    /// </summary>
    public class BuienradarResponse
    {
        public ActualData? Actual { get; set; }
    }

    public class ActualData
    {
        public List<StationMeasurement>? Stationmeasurements { get; set; }
    }

    public class StationMeasurement
    {
        public string? Stationname { get; set; }
        public double Temperature { get; set; }
        public string? Weatherdescription { get; set; }
    }
}