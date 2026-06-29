using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagement.Infrastructure.Services.FileStorage
{
    public class FileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string schoolId, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is required.", nameof(file));
            }
            if (string.IsNullOrWhiteSpace(schoolId))
            {
                throw new ArgumentException("School ID is required.", nameof(schoolId));
            }

            var safeSchoolId = SanitizeFolderName(schoolId);
            var extension = Path.GetExtension(file.FileName);
            var storedFileName = $"{Guid.NewGuid():N}{extension}";

            var webRootPath = EnsureWebRootExists();
            var relativeFolder = Path.Combine("uploads", safeSchoolId);
            var absoluteFolder = Path.Combine(webRootPath, relativeFolder);

            Directory.CreateDirectory(absoluteFolder);
            var absolutePath = Path.Combine(absoluteFolder, storedFileName);

            await using var stream = new FileStream(
                                                    absolutePath,
                                                    FileMode.Create,
                                                    FileAccess.Write,
                                                    FileShare.None
                                                   );

            await file.CopyToAsync(stream, cancellationToken);

            var relativePath = Path.Combine(relativeFolder, storedFileName)
                .Replace("\\", "/");
            return relativePath;
        }

        public Task<bool> DeleteFileAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return Task.FromResult(false);
            }
            var absolutePath = GetAbsolutePath(relativePath);

            if (!File.Exists(absolutePath))
            {
                return Task.FromResult(false);
            }
            File.Delete(absolutePath);
            return Task.FromResult(true);
        }

        public async Task<FileContentResult> OpenReadAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException("Relative path is required.", nameof(relativePath));
            }

            var absolutePath = GetAbsolutePath(relativePath);

            if (!File.Exists(absolutePath))
            {
                throw new FileNotFoundException("File not found.", absolutePath);
            }
            var fileExtension = Path.GetExtension(absolutePath).ToLowerInvariant();
            var contentType = fileExtension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".pdf" => "application/pdf",
                ".webp" => "image/webp",
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                ".flv" => "video/x-flv",
                ".mkv" => "video/x-matroska",
                ".mp3" => "audio/mpeg",
                ".wav" => "audio/wav",
                ".ogg" => "audio/ogg",
                ".flac" => "audio/flac",
                ".m4a" => "audio/mp4",
                ".doc" or ".docx" => "application/msword",
                ".xls" or ".xlsx" => "application/vnd.ms-excel",
                ".txt" => "text/plain",
                ".svg" => "image/svg+xml",
                ".ico" => "image/x-icon",
                _ => "application/octet-stream"
            };

            var fileBytes = await System.IO.File.ReadAllBytesAsync(absolutePath);
            return new FileContentResult(fileBytes, contentType);
        }

        public string GetAbsolutePath(string relativePath)
        {
            var normalizedRelativePath = relativePath.Replace("/", Path.DirectorySeparatorChar.ToString());
            var webRootPath = EnsureWebRootExists();

            return Path.Combine(webRootPath, normalizedRelativePath);
        }

        private string EnsureWebRootExists()
        {
            var webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
            }
            Directory.CreateDirectory(webRootPath);
            return webRootPath;
        }

        private static string SanitizeFolderName(string folderName)
        {
            foreach (var invalidChar in Path.GetInvalidFileNameChars())
            {
                folderName = folderName.Replace(invalidChar, '_');
            }
            return folderName.Trim();
        }
    }
}