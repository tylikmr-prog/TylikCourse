using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private ScheduleRow? _selectedSchedule;
    private GroupRow? _selectedGroupForSchedule;
    private TeacherRow? _selectedTeacherForSchedule;
    private ClassroomRow? _selectedClassroomForSchedule;
    private string _selectedWeekday = Weekdays.Monday;
    private string _selectedStartTime = "09:00";
    private string _selectedEndTime = "10:30";

    public ObservableCollection<ScheduleRow> Schedule { get; } = new();

    public IReadOnlyList<string> WeekdayOptions => Weekdays.All;

    public ScheduleRow? SelectedSchedule
    {
        get => _selectedSchedule;
        set
        {
            if (SetProperty(ref _selectedSchedule, value))
            {
                RefreshCommands();
            }
        }
    }

    public GroupRow? SelectedGroupForSchedule
    {
        get => _selectedGroupForSchedule;
        set
        {
            if (SetProperty(ref _selectedGroupForSchedule, value))
            {
                RefreshCommands();
            }
        }
    }

    public TeacherRow? SelectedTeacherForSchedule
    {
        get => _selectedTeacherForSchedule;
        set
        {
            if (SetProperty(ref _selectedTeacherForSchedule, value))
            {
                RefreshCommands();
            }
        }
    }

    public ClassroomRow? SelectedClassroomForSchedule
    {
        get => _selectedClassroomForSchedule;
        set
        {
            if (SetProperty(ref _selectedClassroomForSchedule, value))
            {
                RefreshCommands();
            }
        }
    }

    public string SelectedWeekday
    {
        get => _selectedWeekday;
        set
        {
            if (SetProperty(ref _selectedWeekday, value))
            {
                RefreshCommands();
            }
        }
    }

    public string SelectedStartTime
    {
        get => _selectedStartTime;
        set
        {
            if (SetProperty(ref _selectedStartTime, value))
            {
                RefreshCommands();
            }
        }
    }

    public string SelectedEndTime
    {
        get => _selectedEndTime;
        set
        {
            if (SetProperty(ref _selectedEndTime, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand AddScheduleCommand { get; private set; } = null!;
    public RelayCommand DeleteScheduleCommand { get; private set; } = null!;

    private void InitializeScheduleCommands()
    {
        AddScheduleCommand = new RelayCommand(_ => AddSchedule(), _ => CanAddSchedule());
        DeleteScheduleCommand = new RelayCommand(_ => DeleteSchedule(), _ => SelectedSchedule is not null);
    }

    private void LoadSchedule()
    {
        var selectedId = SelectedSchedule?.ScheduleId;

        using var context = new AppDbContext();

        var rows = context.Schedule
            .AsNoTracking()
            .OrderForWeek()
            .Select(s => new ScheduleRow
            {
                ScheduleId = s.ScheduleId,
                DayOfWeek = s.DayOfWeek,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                GroupId = s.GroupId,
                GroupName = s.Group.GroupName,
                CourseName = s.Group.Course.CourseName,
                TeacherId = s.TeacherId,
                TeacherName = s.Teacher.FullName,
                ClassroomId = s.ClassroomId,
                RoomNumber = s.Classroom.RoomNumber,
                Floor = s.Classroom.Floor,
                CreatedBy = s.CreatedByAdmin.FullName
            })
            .ToList();

        Schedule.Clear();
        foreach (var row in rows)
        {
            Schedule.Add(row);
        }

        SelectedSchedule = Schedule.FirstOrDefault(s => s.ScheduleId == selectedId);
    }

    private bool CanAddSchedule()
    {
        if (SelectedGroupForSchedule is null ||
            SelectedTeacherForSchedule is null ||
            SelectedClassroomForSchedule is null ||
            string.IsNullOrWhiteSpace(SelectedWeekday) ||
            !TimeSpan.TryParse(SelectedStartTime, out var start) ||
            !TimeSpan.TryParse(SelectedEndTime, out var end))
        {
            return false;
        }

        return end > start;
    }

    private void AddSchedule()
    {
        if (!CanAddSchedule())
        {
            SetStatus("Выберите группу, преподавателя, аудиторию, день и корректный интервал времени.", true);
            return;
        }

        try
        {
            var start = TimeSpan.Parse(SelectedStartTime);
            var end = TimeSpan.Parse(SelectedEndTime);

            using var context = new AppDbContext();

            var group = context.Groups
                .AsNoTracking()
                .Where(g => g.GroupId == SelectedGroupForSchedule!.GroupId)
                .Select(g => new { g.GroupId, g.GroupName, g.CourseId })
                .FirstOrDefault();

            if (group is null)
            {
                SetStatus("Выбранная группа не найдена.", true);
                LoadGroups();
                return;
            }

            var classroom = context.Classrooms
                .AsNoTracking()
                .FirstOrDefault(c => c.ClassroomId == SelectedClassroomForSchedule!.ClassroomId);

            if (classroom is null)
            {
                SetStatus("Выбранная аудитория не найдена.", true);
                LoadClassrooms();
                return;
            }

            var teacherId = SelectedTeacherForSchedule!.TeacherId;

            var teacherTeachesCourse = context.TeacherCourses.Any(tc =>
                tc.TeacherId == teacherId && tc.CourseId == group.CourseId);

            if (!teacherTeachesCourse)
            {
                SetStatus("Преподаватель не назначен на курс этой группы. Назначьте курс во вкладке «Преподаватели».", true);
                return;
            }

            var studentsCount = context.Students.Count(s => s.GroupId == group.GroupId);
            if (studentsCount > classroom.Capacity)
            {
                SetStatus(
                    $"В аудитории {classroom.RoomNumber} только {classroom.Capacity} мест, а в группе «{group.GroupName}» {studentsCount} учащихся.",
                    true);
                return;
            }

            var hasConflict = context.Schedule.Any(s =>
                s.DayOfWeek == SelectedWeekday &&
                s.StartTime < end &&
                s.EndTime > start &&
                (s.GroupId == group.GroupId ||
                 s.TeacherId == teacherId ||
                 s.ClassroomId == classroom.ClassroomId));

            if (hasConflict)
            {
                SetStatus("На это время уже есть занятие у группы, преподавателя или в выбранной аудитории.", true);
                return;
            }

            var entry = new Schedule
            {
                GroupId = group.GroupId,
                TeacherId = teacherId,
                ClassroomId = classroom.ClassroomId,
                DayOfWeek = SelectedWeekday,
                StartTime = start,
                EndTime = end,
                CreatedByAdminId = _session.Id
            };

            context.Schedule.Add(entry);
            context.SaveChanges();

            LoadSchedule();
            LoadOverview();

            SetStatus($"Занятие для группы «{group.GroupName}» добавлено в расписание.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "добавить занятие в расписание");
        }
    }

    private void DeleteSchedule()
    {
        if (SelectedSchedule is null)
        {
            return;
        }

        if (!Confirm($"Удалить занятие группы «{SelectedSchedule.GroupName}» ({SelectedSchedule.DayOfWeek}, {SelectedSchedule.TimeDisplay})?"))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var entry = context.Schedule.FirstOrDefault(s => s.ScheduleId == SelectedSchedule.ScheduleId);
            if (entry is null)
            {
                SetStatus("Занятие уже удалено.", true);
                LoadSchedule();
                return;
            }

            context.Schedule.Remove(entry);
            context.SaveChanges();

            LoadSchedule();
            LoadOverview();

            SetStatus("Занятие удалено из расписания.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить занятие");
        }
    }
}
