namespace CoursesApp.Models;

public sealed class Schedule
{
    public int ScheduleId { get; set; }

    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;

    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;

    public string DayOfWeek { get; set; } = Weekdays.Monday;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public int CreatedByAdminId { get; set; }
    public Admin CreatedByAdmin { get; set; } = null!;
}
