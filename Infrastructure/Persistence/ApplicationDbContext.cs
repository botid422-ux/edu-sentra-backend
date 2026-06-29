using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;
using SchoolManagement.Modules.v1.Attendance.Models.Entities;
using SchoolManagement.Modules.v1.AuditLogs.Models.Entities;
using SchoolManagement.Modules.v1.Events.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Files.Models.Entities;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Leave.Models.Entities;
using SchoolManagement.Modules.v1.Library.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Dtos;
using SchoolManagement.Modules.v1.Notifications.Models.Entities;
using SchoolManagement.Modules.v1.ReferenceData.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;

namespace SchoolManagement.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }


        public DbSet<AcademicClass> AcademicClasses { get; set; }
        public DbSet<AcademicYear> AcademicYears { get; set; }
        public DbSet<FinalGpaGradeScaleItem> FinalGpaGradeScaleItems { get; set; }  
        public DbSet<GradeScaleVersion> GradeScaleVersions { get; set; }
        public DbSet<Holiday> Holidays { get; set; }    
        public DbSet<Section> Sections { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<SubjectGradeScaleItem> SubjectGradeScaleItems { get; set; }


        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public DbSet<AssignmentSubmissionAttachment> AssignmentSubmissionAttachments { get; set; }
        public DbSet<AssignmentAttachment> AssignmentAttachments { get; set; }


        public DbSet<AttendanceSession> AttendanceSessions { get; set; }    
        public DbSet<StudentAttendanceRecord> StudentAttendanceRecords { get; set; }


        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AuditLogAccessRequest> AuditLogAccessRequests { get; set; }


        public DbSet<Event> Events { get; set; }
        public DbSet<EventAudience> EventAudiences { get; set; }
        public DbSet<EventMedia> EventsMedias { get; set; }
        public DbSet<EventMediaAudience> EventMediaAudiences { get; set; }


        public DbSet<Exam>   Exams { get; set; }
        public DbSet<ExamPaper> ExamsPapers { get; set; }    
        public DbSet<ExamSection> ExamSections { get; set; }
        public DbSet<StudentExamMark> StudentExamMarks { get; set; }



        public DbSet<ClassFeeStructure> ClassFeeStructures { get; set; }
        public DbSet<ClassFeeStructureItem> ClassFeeStructureItems { get; set; }
        public DbSet<FeeHead> FeeHeads { get; set; }
        public DbSet<FeePaymentAllocation> FeePaymentAllocations { get; set; }
        public DbSet<FeePaymentProof> FeePaymentProofs { get; set; }
        public DbSet<FeeReceipt> FeeReceipts { get; set; }
        public DbSet<FeeReceiptReversal> FeeReceiptReversals { get; set; }
        public DbSet<FeeReminderLog> FeeReminderLogs { get; set; }
        public DbSet<StudentFeeDue> StudentFeeDues { get; set; }




        public DbSet<StoredFile> StoredFiles { get; set; }




        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<GuardianApplication> GuardianApplications { get; set; }
        public DbSet<GuardianStudentLink> GuardianStudentLinks { get; set; }
        public DbSet<GuardianStudentLinkRequest> GuardianStudentLinkRequests { get; set; }


        public DbSet<EmailOtp> EmailOtps { get; set; }
        public DbSet<PasswordResetHistory> PasswordResetHistories { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }




        public DbSet<LeaveRequest> LeaveRequests { get; set; }



        public DbSet<Book> Books { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }
        public DbSet<BookRenewal> BookRenewals { get; set; }
        public DbSet<LibraryReminderLog> LibraryReminders { get; set; }


        public DbSet<Notice> Notices { get; set; }
        public DbSet<NoticeAttachment> NoticesAttachment { get; set; }


        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserDeviceToken> UserDeviceTokens { get; set; }


        public DbSet<City> Cities { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<Country> Countries { get; set; }



        public DbSet<GuardianRelationshipType> GuardianRelationshipTypes { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<SchoolAdmin> SchoolAdmins { get; set; }
        public DbSet<SchoolAdminRequest> SchoolAdminRequests { get; set; }
        public DbSet<SchoolCodeChangeRequest> SchoolCodeChangeRequests { get; set; }
        public DbSet<SchoolDocument> SchoolDocuments { get; set; }
        public DbSet<SchoolPaymentMethod> SchoolPaymentMethods { get; set; }



        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<PromotionRecord> PromotionRecords { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentApplication> StudentApplications { get; set; }



        public DbSet<StudyMaterial> StudentMaterials { get; set; }
        public DbSet<StudyMaterialAttachment> StudentMaterialAttachments { get; set; }



        public DbSet<ClassTeacherAssignment> ClassTeacherAssignments{ get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<TeacherApplication> TeacherApplications { get; set; }
        public DbSet<TeacherSubjectAssignment> TeacherSubjectAssignments { get; set; }



        public DbSet<BellScheduleDay> BellScheduleDays { get; set; }
        public DbSet<BellScheduleSlot> BellScheduleSlots { get; set; }
        public DbSet<WeeklyTimetableEntry> WeeklyTimetableEntries { get; set; }




               



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }



    }
}
