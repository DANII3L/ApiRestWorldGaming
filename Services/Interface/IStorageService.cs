using Microsoft.AspNetCore.Http;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IStorageService
    {
        Task<string> UploadImageAsync(IFormFile file, string containerName = "images");
        Task<bool> DeleteImageAsync(string imageUrl, string containerName = "images");
        Task<string> GetImageUrlAsync(string imageName, string containerName = "images");
        Task<bool> ImageExistsAsync(string imageName, string containerName = "images");
    }
}
