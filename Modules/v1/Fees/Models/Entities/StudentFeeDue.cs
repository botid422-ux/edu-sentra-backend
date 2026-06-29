using SchoolManagement.Common.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Fees.Models.Entities
{
    public class StudentFeeDue : AuditableEntity
    {
        public string SchoolId { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string EnrollmentId { get; set; } = string.Empty;
        public string AcademicYearId { get; set; } = string.Empty;
        public string FeeHeadId { get; set; } = string.Empty;
        public FeeDueType DueType { get; set; }
        public int? DueYear { get; set; }
        public int? DueMonth { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public FeeDueStatus Status { get; set; } = FeeDueStatus.Unpaid;
        public bool IsSystemGenerated { get; set; }
        public string? Remarks { get; set; }

        public School? School { get; set; }
        public Student? Student { get; set; }
        public Enrollment? Enrollment { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public FeeHead? FeeHead { get; set; }

        public ICollection<FeePaymentAllocation> FeePaymentAllocations { get; set; } = new List<FeePaymentAllocation>();
        public ICollection<FeeReminderLog> FeeReminderLogs { get; set; } = new List<FeeReminderLog>();
    }
}
