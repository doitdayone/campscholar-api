namespace Core.Identity.Constants.Authorization;

public static class ApiPolicy
{
    public const string ReadAccess = "read_access";
    public const string WriteAccess = "write_access";
    public const string UpdateAccess = "update_access";
    public const string DeleteAccess = "delete_access";

    public const string AdminReadAccess = "admin_read_access";
    public const string AdminWriteAccess = "admin_write_access";
    public const string AdminUpdateAccess = "admin_update_access";
    public const string AdminDeleteAccess = "admin_delete_access";
    public const string UpdateProfilePasswordAccess = "update_profile_password_access";

    public const string InstructorReadAccess = "instructor_read_access";
    public const string InstructorWriteAccess = "instructor_write_access";
    public const string InstructorUpdateAccess = "instructor_update_access";
    public const string InstructorDeleteAccess = "instructor_delete_access";

    // For student, supporter and instructor
    public const string CommonUserAccess = "common_user_access";

    // For supporter and instructor
    public const string ContestOrganizerAccess = "contest_organizer_access";

    // For execute code role
    public const string ExecuteCodeAccess = "execute_code_access";

    // For student and instructor (only read access)
    public const string ClassroomReadAccess = "classroom_read_access";
}
