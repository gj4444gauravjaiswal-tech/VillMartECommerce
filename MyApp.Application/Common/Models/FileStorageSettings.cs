namespace MyApp.Application.Common.Models
{
    public class FileStorageSettings
    {
        public string RootFolder { get; set; } = "wwwroot/uploads";
        public int MaxFileSizeMb { get; set; } = 10;
    }
}