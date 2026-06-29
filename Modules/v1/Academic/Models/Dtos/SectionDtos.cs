namespace SchoolManagement.Modules.v1.Academic.Models.Dtos
{
        public class SectionDtos
    {
        public string Id { get; set; } = string.Empty;

        public string SchoolId { get; set; } = string.Empty;

        public string AcademicYearId { get; set; } = string.Empty;

        public string AcademicClassId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsDefault { get; set; }

        public bool IsActive { get; set; }
    }

    public class  SectionAllDetailDto
    {
        public string Id { get; set; } = string.Empty;
        public string SchoolId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string AcademicClassId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public string totalStudent { get; set; } = string.Empty;
        public string totalSubjects { get; set; } = string.Empty;      
        public string totalTeacherAssigned { get; set; } = string.Empty;
        public List<object>? Students { get; set; }
        public List<object>? Teachers { get; set; }
        public List<object>? Subjects { get; set; }

    }






}
