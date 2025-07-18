using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MyMcpSSEServer.Tools
{
    /// <summary>
    /// Tool for retrieving and formatting time information
    /// </summary>
    [McpServerToolType]
    public class TimeTool
    {
        // Dictionary mapping cities to their corresponding timezone IDs
        private static readonly Dictionary<string, string> CityToTimeZoneMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "New York", "Eastern Standard Time" },
            { "Los Angeles", "Pacific Standard Time" },
            { "Chicago", "Central Standard Time" },
            { "Dallas", "Central Standard Time" },
            { "Denver", "Mountain Standard Time" },
            { "Phoenix", "US Mountain Standard Time" },
            { "London", "GMT Standard Time" },
            { "Paris", "Romance Standard Time" },
            { "Berlin", "W. Europe Standard Time" },
            { "Tokyo", "Tokyo Standard Time" },
            { "Sydney", "AUS Eastern Standard Time" },
            { "Shanghai", "China Standard Time" },
            { "Mumbai", "India Standard Time" },
            { "Dubai", "Arabian Standard Time" },
            { "Moscow", "Russian Standard Time" },
        };

        /// <summary>
        /// Gets the current time for a specified city
        /// </summary>
        [McpServerTool]
        [Description("Get the current time for a city")]
        public static string GetCurrentTime(
            [Description("The name of the city to get time for")] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return "Please provide a valid city name.";
            }

            try
            {
                // Try to find the timezone ID for the given city
                if (CityToTimeZoneMap.TryGetValue(city, out string timeZoneId))
                {
                    // Get the timezone info for the specified timezone ID
                    TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                    
                    // Convert the current UTC time to the target timezone
                    DateTime utcNow = DateTime.UtcNow;
                    DateTime cityTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZone);
                    
                    // Format and return the time for the city
                    return $"It is {cityTime.Hour:00}:{cityTime.Minute:00} in {city}.";
                }
                else
                {
                    return $"Sorry, timezone information for {city} is not available.";
                }
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";
            }
        }
    }
}
