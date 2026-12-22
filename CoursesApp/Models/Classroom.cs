namespace CoursesApp.Models;

public sealed class Classroom
{
    public int ClassroomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int Floor { get; set; }

    public ICollection<Schedule> ScheduleEntries { get; set; } = new List<Schedule>();
}
