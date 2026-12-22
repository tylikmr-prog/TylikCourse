namespace CoursesApp.Models;

public sealed class Teacher
{
    public int TeacherId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Group> CuratedGroups { get; set; } = new List<Group>();
    public ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public ICollection<Schedule> ScheduleEntries { get; set; } = new List<Schedule>();
}
