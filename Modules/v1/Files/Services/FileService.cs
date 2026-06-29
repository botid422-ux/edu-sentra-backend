using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services.FileStorage;
using SchoolManagement.Modules.v1.Files.Models.Dtos.SchoolManagement.Modules.v1.Files.Models.Dtos;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Services;

namespace SchoolManagement.Modules.v1.Files.Services;

public class FileService
{
    private readonly ApplicationDbContext _context;
    private readonly FileStorageService _fileStorageService;
    private readonly AuthService _authService;

    public FileService(ApplicationDbContext context, FileStorageService fileStorageService, AuthService authService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _authService = authService;
    }

    //=========================================================================================================================||
    public async Task<FileUploadResponseDto> UploadAsync(IFormFile file, string schoolId, string? uploadedByUserId, bool isPublic, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0) throw new ArgumentException("File is required.", nameof(file));

        if (string.IsNullOrWhiteSpace(schoolId)) throw new ArgumentException("School ID is required.", nameof(schoolId));

        var relativePath = await _fileStorageService.SaveFileAsync(file, schoolId, cancellationToken);
        var storedFileName = Path.GetFileName(relativePath);

        var storedFile = new StoredFile
        {
            SchoolId = schoolId,
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            RelativePath = relativePath,
            ContentType = file.ContentType,
            SizeInBytes = file.Length,
            UploadedByUserId = uploadedByUserId,
            IsPublic = isPublic
        };

        _context.StoredFiles.Add(storedFile);
        await _context.SaveChangesAsync(cancellationToken);

        return new FileUploadResponseDto
        {
            Id = storedFile.Id,
            SchoolId = storedFile.SchoolId,
            OriginalFileName = storedFile.OriginalFileName,
            StoredFileName = storedFile.StoredFileName,          
            ContentType = storedFile.ContentType,
            SizeInBytes = storedFile.SizeInBytes,
            UploadedByUserId = storedFile.UploadedByUserId,
            IsPublic = storedFile.IsPublic,
            CreatedAt = DateTime.UtcNow
        };
    }

    //=========================================================================================================================||
    public async Task<FileContentResult> GetByIdAsync(ApplicationUser user, string fileId, CancellationToken cancellationToken = default)
    {
        var file = await _context.StoredFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == fileId && !x.IsDeleted, cancellationToken);
        if (file == null) { throw new NotFoundException("File not found!"); }
        if (!await _authService.IsUserLinkedToSchoolAsync(user.Id, file.SchoolId)) { throw new ForbiddenException("You cannot access this file"); }

        return (await _fileStorageService.OpenReadAsync(file.RelativePath));
    }

    //=========================================================================================================================||
    public async Task<FileContentResult> OpenReadAsync(ApplicationUser user, string fileId, CancellationToken cancellationToken = default)
    {
        var file = await _context.StoredFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == fileId && !x.IsDeleted, cancellationToken);
        if (file == null) return null;
        if (!await _authService.IsUserLinkedToSchoolAsync(user.Id, file.SchoolId)) { throw new ForbiddenException("You cannot access this file"); }

        return (await _fileStorageService.OpenReadAsync(file.RelativePath));
    }

    //=========================================================================================================================||
    public async Task<bool> SoftDeleteAsync(
        string fileId,
        CancellationToken cancellationToken = default)
    {
        var file = await _context.StoredFiles.FirstOrDefaultAsync(x => x.Id == fileId && !x.IsDeleted, cancellationToken);

        if (file == null) return false;

        file.IsDeleted = true;
        file.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    //=========================================================================================================================||
    public async Task<bool> HardDeleteAsync(
        string fileId,
        CancellationToken cancellationToken = default)
    {
        var file = await _context.StoredFiles.FirstOrDefaultAsync(x => x.Id == fileId, cancellationToken);

        if (file == null) return false;

        await _fileStorageService.DeleteFileAsync(file.RelativePath);

        _context.StoredFiles.Remove(file);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    //=========================================================================================================================||
    public async Task<List<FileListItemDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)

    {
        return await _context.StoredFiles.AsNoTracking()
                                         .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                                         .OrderByDescending(x => x.CreatedAt)
                                         .Select(x => new FileListItemDto
                                         {
                                             Id = x.Id,
                                             OriginalFileName = x.OriginalFileName,
                                             ContentType = x.ContentType,
                                             SizeInBytes = x.SizeInBytes,
                                             IsPublic = x.IsPublic,
                                             CreatedAt = x.CreatedAt
                                         })
                                         .ToListAsync(cancellationToken);
    }
    //=========================================================================================================================||

    public async Task<bool> IsFileAvailable(string fileId, CancellationToken cancellationToken = default(CancellationToken))
    {
        return await _context.StoredFiles.AsNoTracking().AnyAsync(x => x.Id == fileId && !x.IsDeleted, cancellationToken);

    }
    //=========================================================================================================================||

}