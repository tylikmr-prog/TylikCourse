namespace CoursesApp.Models;

public sealed class Group
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int CuratorTeacherId { get; set; }
    public Teacher CuratorTeacher { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<Schedule> ScheduleEntries { get; set; } = new List<Schedule>();
}
