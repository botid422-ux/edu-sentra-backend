namespace SchoolManagement.Common.Auth;

public static class RoleNames
{
    public const string SuperAdmin = "superadmin";
    public const string SchoolAdmin = "schooladmin";
    public const string Teacher = "teacher";
    public const string Student = "student";
    public const string Guardian = "guardian";
    public const string HeadTeacher = "headteacher";
    public const string Librarian = "librarian";

    public const string SchoolManagers = SuperAdmin + "," + SchoolAdmin;
    public const string SchoolReaders = SuperAdmin + "," + SchoolAdmin + "," + HeadTeacher;
}
