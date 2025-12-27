namespace ReportingMaintenanceIssue.Service.IService
{
    public interface IFileUpload
    {
        Task<string> UploadFile(IFormFile file, string folder);
        bool DeleteFile(string filePath);
    }

}
