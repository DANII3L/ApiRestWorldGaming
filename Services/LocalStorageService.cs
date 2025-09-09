using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ApiRestWorldGaming.Services.Interface;
using System.Text.RegularExpressions;

namespace ApiRestWorldGaming.Services
{
    public class LocalStorageService : IStorageService
    {
        private readonly string _uploadPath;
        private readonly string _baseUrl;

        public LocalStorageService(IConfiguration configuration)
        {
            _uploadPath = configuration["LocalStorage:UploadPath"] ?? "wwwroot/uploads";
            _baseUrl = configuration["LocalStorage:BaseUrl"] ?? "/uploads";
            
            // Crear directorio si no existe
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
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

            // Crear directorio del contenedor
            var containerPath = Path.Combine(_uploadPath, containerName);
            if (!Directory.Exists(containerPath))
            {
                Directory.CreateDirectory(containerPath);
            }

            // Generar nombre único para el archivo
            string fileName = GenerateUniqueFileName(file.FileName);
            var filePath = Path.Combine(containerPath, fileName);

            // Guardar el archivo
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Retornar URL relativa
            return $"{_baseUrl}/{containerName}/{fileName}";
        }

        public async Task<bool> DeleteImageAsync(string imageUrl, string containerName = "images")
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;

            try
            {
                var fileName = GetFileNameFromUrl(imageUrl);
                var filePath = Path.Combine(_uploadPath, containerName, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GetImageUrlAsync(string imageName, string containerName = "images")
        {
            var filePath = Path.Combine(_uploadPath, containerName, imageName);
            
            if (File.Exists(filePath))
            {
                return $"{_baseUrl}/{containerName}/{imageName}";
            }

            return string.Empty;
        }

        public async Task<bool> ImageExistsAsync(string imageName, string containerName = "images")
        {
            var filePath = Path.Combine(_uploadPath, containerName, imageName);
            return File.Exists(filePath);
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

        private string GetFileNameFromUrl(string imageUrl)
        {
            try
            {
                var uri = new Uri(imageUrl, UriKind.RelativeOrAbsolute);
                return Path.GetFileName(uri.ToString());
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
