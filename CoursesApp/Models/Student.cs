namespace CoursesApp.Models;

public sealed class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public DateTime? CompletionDate { get; set; }

    public int? GroupId { get; set; }
    public Group? Group { get; set; }

    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
