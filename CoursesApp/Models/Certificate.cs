namespace CoursesApp.Models;

public sealed class Certificate
{
    public int CertificateId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime IssueDate { get; set; }

    public int IssuedByAdminId { get; set; }
    public Admin IssuedByAdmin { get; set; } = null!;

    public string Status { get; set; } = CertificateStatuses.Issued;
}
