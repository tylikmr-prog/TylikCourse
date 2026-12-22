namespace CoursesApp.Models;

public sealed class Admin
{
    public int AdminId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = AdminRoles.Admin;

    public ICollection<Certificate> IssuedCertificates { get; set; } = new List<Certificate>();
    public ICollection<Schedule> CreatedScheduleEntries { get; set; } = new List<Schedule>();
}
