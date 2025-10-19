namespace BreweryApi.Models
{
    /// <summary>
    /// Represents external API configuration settings loaded from appsettings.json.
    /// </summary>
    public class ExternalApiSettings
    {
        public string OpenBreweryApiBaseUrl { get; set; } = string.Empty;
    }
}
