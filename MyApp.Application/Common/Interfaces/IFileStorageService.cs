using Microsoft.AspNetCore.Http;
using MyApp.Application.Common.Models;

namespace MyApp.Application.Common.Interfaces
{
    public interface IFileStorageService
    {
        Task<IReadOnlyList<string>> SaveFilesAsync(IEnumerable<IFormFile> files,CancellationToken cancellationToken = default);

        Task DeleteFileAsync(string fileUrl,CancellationToken cancellationToken = default);
    }
}