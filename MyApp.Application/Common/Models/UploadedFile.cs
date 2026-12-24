namespace MyApp.Application.Common.Models
{
    public class UploadedFile
    {
        public Stream Content { get; set; } = Stream.Null;   // the file's bytes
        public string FileName { get; set; } = string.Empty; // name the user's computer gave it
        public long Length { get; set; }                     // size in bytes
    }
}