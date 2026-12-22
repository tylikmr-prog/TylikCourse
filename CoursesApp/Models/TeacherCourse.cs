namespace CoursesApp.Models;

public sealed class TeacherCourse
{
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
}
