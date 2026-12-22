namespace CoursesApp.ViewModels;

/// <summary>
/// Проекции для отображения в таблицах и списках. В них попадают только нужные поля,
/// поэтому EF не поднимает в память целые графы сущностей.
/// </summary>
public sealed class GroupRow
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string CuratorName { get; set; } = string.Empty;
    public int StudentsCount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string DatesDisplay => $"{StartDate:dd.MM.yyyy} — {EndDate:dd.MM.yyyy}";
}

public sealed class StudentRow
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public int? GroupId { get; set; }
    public string GroupName { get; set; } = "не назначена";
    public string CourseName { get; set; } = "—";
    public string EnrollmentDisplay => EnrollmentDate.ToString("dd.MM.yyyy");
    public string CompletionDisplay => CompletionDate?.ToString("dd.MM.yyyy") ?? "—";
    public string StatusDisplay => CompletionDate.HasValue ? "завершил обучение" : "обучается";
}

public sealed class TeacherRow
{
    public int TeacherId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string CoursesDisplay { get; set; } = "—";
    public int GroupsCount { get; set; }
}

public sealed class CourseRow
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public string TeachersDisplay { get; set; } = "—";
    public int GroupsCount { get; set; }
}

public sealed class ClassroomRow
{
    public int ClassroomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int Floor { get; set; }
    public int LessonsCount { get; set; }
    public string RoomLabel => $"{RoomNumber} · {Capacity} мест";
    public string Details => $"Ауд. {RoomNumber}, {Floor} этаж, {Capacity} мест";
}

public sealed class ScheduleRow
{
    public int ScheduleId { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int ClassroomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string TimeDisplay => $"{StartTime:hh\\:mm}–{EndTime:hh\\:mm}";
    public string RoomDisplay => $"ауд. {RoomNumber}, {Floor} этаж";
}

public sealed class CertificateRow
{
    public int CertificateId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public string IssuedBy { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string IssueDateDisplay => IssueDate.ToString("dd.MM.yyyy");
}

public sealed class AdminSection
{
    public AdminSection(string number, string title)
    {
        Number = number;
        Title = title;
    }

    public string Number { get; }
    public string Title { get; }
}
