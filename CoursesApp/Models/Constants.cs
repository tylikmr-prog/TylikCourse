namespace CoursesApp.Models;

public static class AdminRoles
{
    public const string Admin = "admin";
    public const string SuperAdmin = "superadmin";
}

public static class CertificateStatuses
{
    public const string Issued = "выдан";
    public const string Revoked = "отозван";
}

public static class Weekdays
{
    public const string Monday = "Пн";
    public const string Tuesday = "Вт";
    public const string Wednesday = "Ср";
    public const string Thursday = "Чт";
    public const string Friday = "Пт";
    public const string Saturday = "Сб";

    public static readonly string[] All = { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday };
}
