namespace MyApp.Application.Common.Models;

public sealed class FirebaseSettings
{
    public const string SectionName = "Firebase";
    public string ProjectId { get; set; } = string.Empty;
    public string CredentialsPath { get; set; } = "secure/firebase-service-account.json";
}
