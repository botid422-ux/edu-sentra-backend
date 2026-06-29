namespace SchoolManagement.Modules.v1.Academic.Models.Dtos
{
    public class HolidayDto
    {
        public string Id { get; set; } = string.Empty;
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class HolidayIsHolidayResultDto
    {
        public bool IsHoliday { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
