namespace SchoolManagement.Modules.v1.Files.Models.Dtos
{
    namespace SchoolManagement.Modules.v1.Files.Models.Dtos
    {
        public class FileUploadResponseDto
        {
            public string Id { get; set; } = string.Empty;
            public string SchoolId { get; set; } = string.Empty;
            public string OriginalFileName { get; set; } = string.Empty;
            public string StoredFileName { get; set; } = string.Empty;           
            public string ContentType { get; set; } = string.Empty;
            public long SizeInBytes { get; set; }
            public bool IsPublic { get; set; }
            public string? UploadedByUserId { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public class FileDetailDto
        {
            public string Id { get; set; } = string.Empty;
            public string SchoolId { get; set; } = string.Empty;
            public string OriginalFileName { get; set; } = string.Empty;
            public string StoredFileName { get; set; } = string.Empty;
            public string RelativePath { get; set; } = string.Empty;
            public string ContentType { get; set; } = string.Empty;
            public long SizeInBytes { get; set; }
            public bool IsPublic { get; set; }
            public string? UploadedByUserId { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? UpdatedAt { get; set; }
        }

        public class FileListItemDto
        {
            public string Id { get; set; } = string.Empty;
            public string OriginalFileName { get; set; } = string.Empty;
            public string ContentType { get; set; } = string.Empty;
            public long SizeInBytes { get; set; }
            public bool IsPublic { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public class FileQueryDto
        {
            public string? Search { get; set; }
            public string? ContentType { get; set; }
            public bool? IsPublic { get; set; }
            public string? UploadedByUserId { get; set; }
            public int PageNumber { get; set; } = 1;
            public int PageSize { get; set; } = 10;
        }
    }
}