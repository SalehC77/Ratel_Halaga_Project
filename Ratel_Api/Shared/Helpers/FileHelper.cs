using Microsoft.AspNetCore.Http;

namespace Ratel_Api.Shared.Helpers
{
    public static class FileHelper
    {
        public const string AllowedImageExtensions = ".jpg,.jpeg,.png";
        private const string ImagesFolderName = "Images";

        public const string AllowedPdfExtension = ".pdf";
        public const int MaxPdfSizeInMB = 5;
        public const int MaxPdfSizeInBytes = MaxPdfSizeInMB * 1024 * 1024;

        public async static Task<string> SaveImageAsync(IFormFile file, string baseUrl)
        {
            if (file == null || file.Length == 0)
                throw new Exception("No file uploaded");

            var extension = Path.GetExtension(file.FileName)?.ToLower();
            var allowedImageExts = AllowedImageExtensions
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLower());

            if (!allowedImageExts.Contains(extension))
                throw new Exception("Only image files (.jpg, .jpeg, .png) are allowed.");

            var imageFolderPath = Path.Combine(Directory.GetCurrentDirectory(), ImagesFolderName);
            if (!Directory.Exists(imageFolderPath))
                Directory.CreateDirectory(imageFolderPath);

            var fileName = Guid.NewGuid().ToString() + extension;
            var fullPath = Path.Combine(imageFolderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var imageUrl = $"{baseUrl}/{ImagesFolderName}/{fileName}";
            return imageUrl;
        }


        public static async Task<string> SavePdfAsync(IFormFile file, string destination)
        {
            try
            {
                if (file == null)
                    throw new ArgumentNullException(nameof(file), "The file cannot be null.");

                if (string.IsNullOrWhiteSpace(destination))
                    throw new ArgumentException("Destination path cannot be empty.", nameof(destination));

                var extension = Path.GetExtension(file.FileName)?.ToLower();
                if (extension != AllowedPdfExtension)
                    throw new Exception("Only PDF files (.pdf) are allowed.");

                if (file.Length > MaxPdfSizeInBytes)
                    throw new Exception($"PDF size exceeds the maximum allowed size of {MaxPdfSizeInMB} MB.");

                CreateFolderIfDoesNotExist(destination);

                var newFileName = $"{Guid.NewGuid()}{extension}";
                var newFilePath = Path.Combine(destination, newFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return newFilePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving PDF: {ex.Message}");
                return string.Empty;
            }
        }

        public static bool DeleteFile(string file, string destination)
        {
            try
            {
                string filePath = Path.Combine(destination, file);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file: {ex.Message}");
                return false;
            }
        }

        public static void CreateFolderIfDoesNotExist(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                try
                {
                    Directory.CreateDirectory(folderPath);
                }
                catch
                {
                    throw new Exception("Error while creating folder.");
                }
            }
        }
    }
}
