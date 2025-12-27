
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class FileUpload : IFileUpload
    {
        private readonly IWebHostEnvironment _env;

        public FileUpload(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> UploadFile(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            // ถ้า WebRootPath ไม่มี → fallback
            var webRoot = _env.WebRootPath
                          ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            // images/technicians
            var folderPath = Path.Combine(
            webRoot,
            folder.TrimStart('/')
             );

            // 🔥 สร้างโฟลเดอร์ทั้งหมดถ้ายังไม่มี
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(folderPath, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            // path ที่เก็บลง DB (ใช้กับ frontend)
            return $"{folder}/{fileName}";
        }

        public bool DeleteFile(string filePath)
        {
            var webRoot = _env.WebRootPath
                          ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var fullPath = Path.Combine(webRoot, filePath.TrimStart('/'));

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }

            return false;
        }
    }

}
