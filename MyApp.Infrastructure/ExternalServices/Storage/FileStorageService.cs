using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Models;

namespace MyApp.Infrastructure.ExternalServices.Storage
{
    public sealed class FileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;
        private readonly string _publicPath;
        private readonly long _maxFileSizeBytes;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {".jpg",".jpeg",".png",".gif",".pdf",".doc",".docx",".xls",".xlsx",".mp3",".mp4"};

        public FileStorageService(IOptions<FileStorageSettings> options)
        {
            FileStorageSettings settings = options.Value;

            _uploadPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(),settings.RootFolder));
            _maxFileSizeBytes = settings.MaxFileSizeMb * 1024L * 1024L;
            string publicPath = settings.RootFolder.Replace('\\', '/').Trim('/');

            if (publicPath.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
            {
                publicPath = publicPath["wwwroot/".Length..];
            }

            _publicPath = "/" + publicPath.Trim('/') + "/";
        }

        public async Task<IReadOnlyList<string>> SaveFilesAsync(IEnumerable<IFormFile> files,CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(files);

            List<IFormFile> fileList = files.Where(file => file is not null).ToList();

            if (fileList.Count == 0)
            {
                throw new ArgumentException("At least one file is required.",nameof(files));
            }

            Directory.CreateDirectory(_uploadPath);

            List<string> savedUrls = new();
            List<string> savedPhysicalPaths = new();

            try
            {
                foreach (IFormFile file in fileList)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (file.Length == 0)
                    {
                        throw new ArgumentException($"The file '{file.FileName}' is empty.");
                    }

                    if (file.Length > _maxFileSizeBytes)
                    {
                        throw new ArgumentException($"The file '{file.FileName}' exceeds the maximum size.");
                    }

                    string extension = Path.GetExtension(file.FileName);

                    if (!AllowedExtensions.Contains(extension))
                    {
                        throw new ArgumentException($"The file type '{extension}' is not allowed.");
                    }

                    // हर file के लिए folder अलग से decide होगा।
                    string folderName = GetFolderName(file);
                    string folderPath = Path.Combine(_uploadPath, folderName);
                    Directory.CreateDirectory(folderPath);

                    string generatedFileName = $"{Guid.NewGuid():N}{extension}";
                    string physicalPath = Path.Combine(folderPath, generatedFileName);

                    await using FileStream stream = new(physicalPath,FileMode.CreateNew,FileAccess.Write,FileShare.None,bufferSize: 64 * 1024,options: FileOptions.Asynchronous);

                    await file.CopyToAsync(stream,cancellationToken);
                    savedPhysicalPaths.Add(physicalPath);
                    savedUrls.Add($"{_publicPath}{folderName}/{generatedFileName}");
                }

                return savedUrls;
            }
            catch
            {
                foreach (string physicalPath in savedPhysicalPaths)
                {
                    if (File.Exists(physicalPath))
                    {
                        File.Delete(physicalPath);
                    }
                }
                throw;
            }
        }

        public Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                return Task.CompletedTask;
            }

            string normalizedUrl = fileUrl.Replace('\\', '/').TrimStart('/');

            string publicRoot = _publicPath.Trim('/');

            if (!normalizedUrl.StartsWith(publicRoot + "/",StringComparison.OrdinalIgnoreCase))
            {
                return Task.CompletedTask;
            }

            string relativePath = normalizedUrl[publicRoot.Length..].TrimStart('/');

            string fullPath = Path.GetFullPath(Path.Combine(_uploadPath, relativePath));

            string uploadRoot = Path.GetFullPath(_uploadPath).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(uploadRoot,StringComparison.OrdinalIgnoreCase))
            {
                return Task.CompletedTask;
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        private static string GetFolderName(IFormFile file)
        {
            string contentType =
                file.ContentType?.ToLowerInvariant() ?? string.Empty;

            if (contentType.StartsWith("image/"))
            {
                return "images";
            }

            if (contentType.StartsWith("audio/"))
            {
                return "audio";
            }

            if (contentType.StartsWith("video/"))
            {
                return "video";
            }

            if (contentType is "application/pdf" or "application/msword" or
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" or "application/vnd.ms-excel" or
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                return "documents";
            }

            return "others";
        }
    }
}