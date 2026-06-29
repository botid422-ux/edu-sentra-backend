using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Enums;

namespace SchoolManagement.Modules.v1.Teachers.Models.Entities
{
    public class Teacher:SoftDeletableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string ApplicationUserId { get; set; } = string.Empty;
        public string? Level { get; set; }
        public Qualification? Qualification { get; set; } = null;
        public string? ExpertiseSubject { get; set; } = string.Empty;
        public DateOnly? TeachingStartDate { get; set; } = null;

        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public School? School { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
                
        public ICollection<ClassTeacherAssignment> ClassTeacherAssignments { get; set; } = new List<ClassTeacherAssignment>();
        public ICollection<TeacherSubjectAssignment> TeacherSubjectAssignments { get; set; } = new List<TeacherSubjectAssignment>();

    }
}
