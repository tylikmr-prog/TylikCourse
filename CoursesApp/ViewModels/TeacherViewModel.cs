using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed class TeacherViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly UserSession _session;

    private string _fullName = string.Empty;
    private string _login = string.Empty;
    private string _statusMessage = string.Empty;
    private bool _statusIsError;
    private bool _hasSchedule;
    private bool _hasCuratedGroups;
    private bool _hasCourses;

    public TeacherViewModel(INavigationService navigation, UserSession session)
    {
        _navigation = navigation;
        _session = session;

        LogoutCommand = new RelayCommand(_ => _navigation.NavigateToLogin());

        LoadData();
    }

    public ObservableCollection<ScheduleRow> Schedule { get; } = new();
    public ObservableCollection<GroupRow> CuratedGroups { get; } = new();
    public ObservableCollection<CourseRow> Courses { get; } = new();

    public string FullName
    {
        get => _fullName;
        private set => SetProperty(ref _fullName, value);
    }

    public string Login
    {
        get => _login;
        private set => SetProperty(ref _login, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public bool StatusIsError
    {
        get => _statusIsError;
        private set => SetProperty(ref _statusIsError, value);
    }

    public bool HasSchedule
    {
        get => _hasSchedule;
        private set => SetProperty(ref _hasSchedule, value);
    }

    public bool HasCuratedGroups
    {
        get => _hasCuratedGroups;
        private set => SetProperty(ref _hasCuratedGroups, value);
    }

    public bool HasCourses
    {
        get => _hasCourses;
        private set => SetProperty(ref _hasCourses, value);
    }

    public RelayCommand LogoutCommand { get; }

    private void LoadData()
    {
        try
        {
            using var context = new AppDbContext();

            var teacher = context.Teachers
                .AsNoTracking()
                .Where(t => t.TeacherId == _session.Id)
                .Select(t => new { t.FullName, t.Login })
                .FirstOrDefault();

            if (teacher is null)
            {
                SetStatus("Учётная запись преподавателя не найдена.", true);
                return;
            }

            FullName = teacher.FullName;
            Login = teacher.Login;

            var courses = context.TeacherCourses
                .AsNoTracking()
                .Where(tc => tc.TeacherId == _session.Id)
                .OrderBy(tc => tc.Course.CourseName)
                .Select(tc => new CourseRow
                {
                    CourseId = tc.CourseId,
                    CourseName = tc.Course.CourseName,
                    Description = tc.Course.Description,
                    DurationHours = tc.Course.DurationHours
                })
                .ToList();

            var curatedGroups = context.Groups
                .AsNoTracking()
                .Where(g => g.CuratorTeacherId == _session.Id)
                .OrderByDescending(g => g.StartDate)
                .Select(g => new GroupRow
                {
                    GroupId = g.GroupId,
                    GroupName = g.GroupName,
                    CourseName = g.Course.CourseName,
                    CuratorName = g.CuratorTeacher.FullName,
                    StudentsCount = g.Students.Count,
                    StartDate = g.StartDate,
                    EndDate = g.EndDate
                })
                .ToList();

            var scheduleRows = context.Schedule
                .AsNoTracking()
                .Where(s => s.TeacherId == _session.Id)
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

            Courses.Clear();
            foreach (var course in courses)
            {
                Courses.Add(course);
            }

            CuratedGroups.Clear();
            foreach (var group in curatedGroups)
            {
                CuratedGroups.Add(group);
            }

            Schedule.Clear();
            foreach (var row in scheduleRows)
            {
                Schedule.Add(row);
            }

            HasCourses = Courses.Count > 0;
            HasCuratedGroups = CuratedGroups.Count > 0;
            HasSchedule = Schedule.Count > 0;
        }
        catch (Exception ex)
        {
            SetStatus("Не удалось загрузить данные: " + ex.GetBaseException().Message, true);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }
}
