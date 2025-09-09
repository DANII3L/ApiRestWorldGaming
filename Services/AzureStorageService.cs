using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ApiRestWorldGaming.Services.Interface;
using System.Text.RegularExpressions;

namespace ApiRestWorldGaming.Services
{
    public class AzureStorageService : IStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _connectionString;

        public AzureStorageService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureStorage") ?? 
                               configuration["AzureStorage:ConnectionString"];
            
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new ArgumentException("Azure Storage connection string is not configured");
            }
            
            _blobServiceClient = new BlobServiceClient(_connectionString);
        }

        public async Task<string> UploadImageAsync(IFormFile file, string containerName = "images")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            // Validar tipo de archivo
            if (!IsValidImageFile(file))
                throw new ArgumentException("Invalid image file type. Only JPG, PNG, GIF are allowed.");

            // Validar tamaño (máximo 5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("File size exceeds 5MB limit.");

            // Generar nombre único para el archivo
            string fileName = GenerateUniqueFileName(file.FileName);
            
            // Obtener el contenedor
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            // Obtener el blob client
            var blobClient = containerClient.GetBlobClient(fileName);

            // Subir el archivo
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            // Configurar el blob como público para lectura
            await blobClient.SetAccessTierAsync(AccessTier.Hot);
            
            // Configurar headers para cache
            var headers = new BlobHttpHeaders
            {
                ContentType = file.ContentType,
                CacheControl = "public, max-age=31536000" // 1 año de cache
            };
            await blobClient.SetHttpHeadersAsync(headers);

            return blobClient.Uri.ToString();
        }

        public async Task<bool> DeleteImageAsync(string imageUrl, string containerName = "images")
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                var blobName = GetBlobNameFromUrl(imageUrl);
                var blobClient = containerClient.GetBlobClient(blobName);

                var response = await blobClient.DeleteIfExistsAsync();
                return response.Value;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetImageUrlAsync(string imageName, string containerName = "images")
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(imageName);

            if (await blobClient.ExistsAsync())
            {
                return blobClient.Uri.ToString();
            }

            return string.Empty;
        }

        public async Task<bool> ImageExistsAsync(string imageName, string containerName = "images")
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(imageName);

            return await blobClient.ExistsAsync();
        }

        private bool IsValidImageFile(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var allowedMimeTypes = new[] { 
                "image/jpeg", 
                "image/png", 
                "image/gif", 
                "image/webp" 
            };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var mimeType = file.ContentType.ToLowerInvariant();

            return allowedExtensions.Contains(extension) && 
                   allowedMimeTypes.Contains(mimeType);
        }

        private string GenerateUniqueFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
            
            // Limpiar el nombre del archivo (solo letras, números y guiones)
            var cleanName = Regex.Replace(fileNameWithoutExtension, @"[^a-zA-Z0-9\-]", "");
            
            // Generar timestamp único
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
            var random = Guid.NewGuid().ToString("N").Substring(0, 8);
            
            return $"{cleanName}_{timestamp}_{random}{extension}";
        }

        private string GetBlobNameFromUrl(string imageUrl)
        {
            try
            {
                var uri = new Uri(imageUrl);
                var segments = uri.Segments;
                return segments.Last();
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
