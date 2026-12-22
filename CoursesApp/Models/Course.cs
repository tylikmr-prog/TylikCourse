namespace CoursesApp.Models;

public sealed class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }

    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
