using SchoolManagement.Modules.v1.Academic.Models.Enums;

namespace SchoolManagement.Modules.v1.Academic.Models.Dtos
{
    public class AcademicYearDtos
    {
       public string Id { get; set; } = string.Empty;
       public string SchoolId { get; set; }= string.Empty;
       public string Name { get; set; } = string.Empty;
       public DateOnly StartDate { get; set; } 
       public DateOnly EndDate { get; set; } 
       public AcademicYearStatus Status { get; set; }
       public DateTime? PublishedAt { get; set; } 
       public string? PublishedByUserId { get; set; } = string.Empty;
        public DateTime? ClosedAt { get; set; }   
       public string? ClosedByUserId { get; set; } = string.Empty;

    }
}
