namespace MyApp.Application.Common.Models
{
    /// <summary>Mirrors the "Frontend" section of appsettings.json.</summary>
    public class FrontendSettings
    {
        public const string SectionName = "Frontend";

        public string BaseUrl { get; set; } = "http://localhost:5173";
    }
}