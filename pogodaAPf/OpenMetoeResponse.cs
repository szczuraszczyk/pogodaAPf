using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace pogodaAPf
{
    internal class OpenMetoeResponse
    {
        [JsonPropertyName("current")] //mapowanie JSON na właściwość Current
        public CurrentWeather Current { get; set; }
        [JsonPropertyName("current_units")] //mapowanie JSON na właściwość Current_Unit
        public Current_Units CurrentUnits { get; set; }
    }

    internal class CurrentWeather 
    {
        [JsonPropertyName("time")]
        public string Time { get; set; }

        [JsonPropertyName("temperature_2m")]
        public double Temperature { get; set; }
        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed { get; set; }
        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }
    }

    internal class Current_Units
    {
        [JsonPropertyName("temperature_2m")]
        public string Temperature { get; set; }
        [JsonPropertyName("wind_speed_10m")]
        public string WindSpeed { get; set; }
    }
}
