using GymSystemManagement.Services.Interfaces;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace GymSystemManagement.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment env;
        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }

        private const long MaxfileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtension = { ".jpg", "jpeg", "png" }; 
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxfileSize) return null;
            var Extension = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) ||! AllowedExtension.Contains(Extension)) return null;

            var uploadFolerPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadFolerPath);
            var storedFileName = $"{Guid.NewGuid()}{Extension}";

            var FileFullPath = Path.Combine(uploadFolerPath, storedFileName);
            try
            {
                using var FileStream = new FileStream(FileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(FileStream , ct);
                return storedFileName;
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }




        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.ContentRootPath, folderName);
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if(!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream stream, string ContentType) ?GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant( )switch{
                ".jpg" or "jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ =>"application/octet"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, contentType);

        
        }
    }
}
