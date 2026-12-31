namespace HireFlow.Common.Enums;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Recruiter = "Recruiter";
    public const string HiringManager = "HiringManager";
    public const string Applicant = "Applicant";

    public static readonly string[] All = [Admin, Recruiter, HiringManager, Applicant];
}
