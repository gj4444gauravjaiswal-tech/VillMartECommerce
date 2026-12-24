namespace MyApp.Application.Common.Models
{
    public sealed class StoredFileResult
    {
        public string OriginalFileName { get; init; } = string.Empty;
        public string StoredFileName { get; init; } = string.Empty;
        public string FileUrl { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long FileSize { get; init; }
        public string FolderName { get; init; } = string.Empty;
    }
}