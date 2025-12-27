using Microsoft.EntityFrameworkCore;
using ReportingMaintenanceIssue.Data;
using ReportingMaintenanceIssue.Models;
using ReportingMaintenanceIssue.Models.Dtos.IssueDto;
using ReportingMaintenanceIssue.Service.IService;
using ReportingMaintenanceIssue.utility;

namespace ReportingMaintenanceIssue.Service
{
    public class IssueService : IIssueService
    {
        private readonly ApplicationDbContext _db;
        private readonly IFileUpload _fileUpload;

        public IssueService(
            ApplicationDbContext db,
            IFileUpload fileUpload)
        {
            _db = db;
            _fileUpload = fileUpload;
        }

        // =====================================================
        // CREATE (USER)
        // =====================================================
        public async Task<IssueDto> CreateAsync(string userId, IssueCreateDto dto)
        {
            string? imagePath = null;

            if (dto.Image != null)
                imagePath = await _fileUpload.UploadFile(dto.Image, SD.IssueImgPath);


            var issue = new Issue
            {
                UserId = userId,
                CategoryId = dto.CategoryId,
                LocationId = dto.LocationId,
                Title = dto.Title,
                Description = dto.Description,
                ImagePath = imagePath,
                Status = SD.Status_Pending,
                CreatedAt = DateTime.UtcNow
            };

            _db.Issues.Add(issue);
            await _db.SaveChangesAsync();

            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // GET ALL (ADMIN)
        // =====================================================
        public async Task<List<IssueListDto>> GetAllAsync()
        {
            return await _db.Issues
                .Include(i => i.Category)
                .Include(i => i.Location)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // GET MY ISSUES (USER)
        // =====================================================
        public async Task<List<IssueListDto>> GetMyIssuesAsync(string userId)
        {
            return await _db.Issues
                .Where(i => i.UserId == userId)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => MapToListDto(i))
                .ToListAsync();
        }

        // =====================================================
        // GET DETAIL
        // =====================================================
        public async Task<IssueDto?> GetByIdAsync(int id)
        {
            var issue = await _db.Issues
                .Include(i => i.User)
                .Include(i => i.Category)
                .Include(i => i.Location)
                .Include(i => i.AssignedTo)
                .FirstOrDefaultAsync(i => i.Id == id);

            return issue == null ? null : MapToDto(issue);
        }

        // =====================================================
        // USER UPDATE (แก้เฉพาะของตัวเอง)
        // =====================================================
        public async Task<IssueDto?> UserUpdateAsync(
            string userId,
            IssueUserUpdateDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null || issue.UserId != userId)
                return null;

            issue.Title = dto.Title;
            issue.Description = dto.Description;
            issue.CategoryId = dto.CategoryId;
            issue.LocationId = dto.LocationId;
            issue.UpdatedAt = DateTime.UtcNow;

            if (dto.Image != null)
            {
                if (!string.IsNullOrWhiteSpace(issue.ImagePath))
                    _fileUpload.DeleteFile(issue.ImagePath);

                issue.ImagePath = await _fileUpload.UploadFile(
                    dto.Image,
                    SD.IssueImgPath
                );
            }


            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // ADMIN / TECH UPDATE STATUS
        // =====================================================
        public async Task<IssueDto?> UpdateStatusAsync(IssueUpdateStatusDto dto)
        {
            var issue = await _db.Issues.FindAsync(dto.Id);
            if (issue == null) return null;

            // ✅ validate status
            if (!SD.IssueStatuses.Contains(dto.Status))
                throw new Exception("Invalid issue status.");

            // ✅ optional: validate transition
            if (!CanChangeStatus(issue.Status, dto.Status))
                throw new Exception("Invalid status transition.");

            issue.Status = dto.Status;
            issue.AssignedToId = dto.AssignedToId;
            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return await GetByIdAsync(issue.Id);
        }

        // =====================================================
        // 🔁 MAPPERS
        // =====================================================
        private static IssueListDto MapToListDto(Issue i)
        {
            return new IssueListDto
            {
                Id = i.Id,
                Title = i.Title,
                Status = i.Status,
                CategoryName = i.Category.CategoryName,
                LocationName = i.Location.Name,
                CreatedAt = i.CreatedAt
            };
        }

        private static IssueDto MapToDto(Issue i)
        {
            return new IssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Status = i.Status,
                UserId = i.UserId,
                UserName = i.User.UserName,
                CategoryId = i.CategoryId,
                CategoryName = i.Category.CategoryName,
                LocationId = i.LocationId,
                LocationName = i.Location.Name,
                AssignedToId = i.AssignedToId,
                AssignedToName = i.AssignedTo != null
                    ? i.AssignedTo.UserName
                    : null,
                ImagePath = i.ImagePath,
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            };
        }

        // =====================================================
        // 🔒 STATUS FLOW CONTROL
        // =====================================================
        private static bool CanChangeStatus(string current, string next)
        {
            return current switch
            {
                SD.Status_Pending =>
                    next == SD.Status_Assigned ||
                    next == SD.Status_Rejected,

                SD.Status_Assigned =>
                    next == SD.Status_InProgress,

                SD.Status_InProgress =>
                    next == SD.Status_Completed ||
                    next == SD.Status_Cancelled,

                _ => false
            };
        }
    }
}
