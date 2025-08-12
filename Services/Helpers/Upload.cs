using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace Services.Helpers
{
    public class Upload
    {
        // Allowed image signatures
        private static readonly byte[][] ImageSignatures = new[]
        {
            new byte[] { 0xFF, 0xD8, 0xFF },             // JPEG
            new byte[] { 0x89, 0x50, 0x4E, 0x47 },       // PNG
            new byte[] { 0x47, 0x49, 0x46, 0x38 },       // GIF
            new byte[] { 0x42, 0x4D }                    // BMP
        };

        public static string UploadFiles(string ext, string base64String, string folderName, int maxFileSizeKB = 2048)
        {
            byte[] bytes = Convert.FromBase64String(base64String);

            if (bytes.Length > maxFileSizeKB * 1024)
                throw new InvalidOperationException($"File size exceeds {maxFileSizeKB} KB limit.");

            if (!IsValidImageSignature(bytes))
                throw new InvalidOperationException("Invalid image file format.");

            string filename = Guid.NewGuid().ToString().Substring(0, 10) + ext;
            string dirPath = Path.Combine("Resources", folderName);
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);

            string fullPath = Path.Combine(dirPath, filename);

            File.WriteAllBytes(fullPath, bytes);

            return fullPath.Replace('\\', '/');
        }

        public static string SaveFileToResources(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            var rootPath = Directory.GetCurrentDirectory();

            var folderPath = Path.Combine(rootPath, "Resources", folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var relativePath = Path.Combine("Resources", folderName, fileName).Replace("\\", "/");
            return relativePath;
        }

        public static void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
        private static bool IsValidImageSignature(byte[] fileBytes)
        {
            return ImageSignatures.Any(sig =>
                fileBytes.Length >= sig.Length &&
                sig.SequenceEqual(fileBytes.Take(sig.Length)));
        }
    }
}
