using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed class StudentViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly UserSession _session;

    private string _fullName = string.Empty;
    private string _login = string.Empty;
    private int _birthYear;
    private string _enrollmentDateDisplay = "—";
    private string _completionDateDisplay = "—";
    private string _groupName = "не назначена";
    private string _courseName = "—";
    private string _curatorName = "—";
    private string _statusText = "Ожидает зачисления";
    private bool _hasGroup;
    private bool _hasSchedule;
    private bool _hasAvailableGroups;
    private bool _hasCertificates;
    private string _statusMessage = string.Empty;
    private bool _statusIsError;

    public StudentViewModel(INavigationService navigation, UserSession session)
    {
        _navigation = navigation;
        _session = session;

        EnrollCommand = new RelayCommand(ExecuteEnroll, CanExecuteEnroll);
        LogoutCommand = new RelayCommand(_ => _navigation.NavigateToLogin());

        LoadData();
    }

    public ObservableCollection<ScheduleRow> Schedule { get; } = new();
    public ObservableCollection<GroupRow> AvailableGroups { get; } = new();
    public ObservableCollection<CertificateRow> Certificates { get; } = new();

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

    public int BirthYear
    {
        get => _birthYear;
        private set => SetProperty(ref _birthYear, value);
    }

    public string EnrollmentDateDisplay
    {
        get => _enrollmentDateDisplay;
        private set => SetProperty(ref _enrollmentDateDisplay, value);
    }

    public string CompletionDateDisplay
    {
        get => _completionDateDisplay;
        private set => SetProperty(ref _completionDateDisplay, value);
    }

    public string GroupName
    {
        get => _groupName;
        private set => SetProperty(ref _groupName, value);
    }

    public string CourseName
    {
        get => _courseName;
        private set => SetProperty(ref _courseName, value);
    }

    public string CuratorName
    {
        get => _curatorName;
        private set => SetProperty(ref _curatorName, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public bool HasGroup
    {
        get => _hasGroup;
        private set
        {
            if (SetProperty(ref _hasGroup, value))
            {
                OnPropertyChanged(nameof(IsNewStudent));
                RefreshCommands();
            }
        }
    }

    public bool IsNewStudent => !HasGroup;

    public bool HasSchedule
    {
        get => _hasSchedule;
        private set => SetProperty(ref _hasSchedule, value);
    }

    public bool HasAvailableGroups
    {
        get => _hasAvailableGroups;
        private set => SetProperty(ref _hasAvailableGroups, value);
    }

    public bool HasCertificates
    {
        get => _hasCertificates;
        private set => SetProperty(ref _hasCertificates, value);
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

    public RelayCommand EnrollCommand { get; }
    public RelayCommand LogoutCommand { get; }

    private void LoadData()
    {
        try
        {
            using var context = new AppDbContext();

            var info = context.Students
                .AsNoTracking()
                .Where(s => s.StudentId == _session.Id)
                .Select(s => new
                {
                    s.FullName,
                    s.Login,
                    s.BirthYear,
                    s.EnrollmentDate,
                    s.CompletionDate,
                    s.GroupId,
                    GroupName = s.Group != null ? s.Group.GroupName : null,
                    CourseName = s.Group != null ? s.Group.Course.CourseName : null,
                    CuratorName = s.Group != null ? s.Group.CuratorTeacher.FullName : null
                })
                .FirstOrDefault();

            if (info is null)
            {
                SetStatus("Учётная запись студента не найдена.", true);
                return;
            }

            FullName = info.FullName;
            Login = info.Login;
            BirthYear = info.BirthYear;
            EnrollmentDateDisplay = info.EnrollmentDate.ToString("dd.MM.yyyy");
            CompletionDateDisplay = info.CompletionDate?.ToString("dd.MM.yyyy") ?? "—";
            GroupName = info.GroupName ?? "не назначена";
            CourseName = info.CourseName ?? "—";
            CuratorName = info.CuratorName ?? "—";
            HasGroup = info.GroupId.HasValue;
            StatusText = info.CompletionDate.HasValue
                ? "Обучение завершено"
                : info.GroupId.HasValue
                    ? "Обучение идёт"
                    : "Ожидает зачисления";

            Schedule.Clear();
            AvailableGroups.Clear();

            if (info.GroupId.HasValue)
            {
                var scheduleRows = context.Schedule
                    .AsNoTracking()
                    .Where(s => s.GroupId == info.GroupId.Value)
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

                foreach (var row in scheduleRows)
                {
                    Schedule.Add(row);
                }
            }
            else
            {
                var available = context.Groups
                    .AsNoTracking()
                    .Where(g => g.EndDate >= DateTime.Today)
                    .OrderBy(g => g.StartDate)
                    .ThenBy(g => g.GroupName)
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

                foreach (var row in available)
                {
                    AvailableGroups.Add(row);
                }
            }

            var certificates = context.Certificates
                .AsNoTracking()
                .Where(c => c.StudentId == _session.Id)
                .OrderByDescending(c => c.IssueDate)
                .Select(c => new CertificateRow
                {
                    CertificateId = c.CertificateId,
                    CertificateNumber = c.CertificateNumber,
                    StudentId = c.StudentId,
                    StudentName = c.Student.FullName,
                    CourseId = c.CourseId,
                    CourseName = c.Course.CourseName,
                    IssueDate = c.IssueDate,
                    IssuedBy = c.IssuedByAdmin.FullName,
                    Status = c.Status
                })
                .ToList();

            Certificates.Clear();
            foreach (var certificate in certificates)
            {
                Certificates.Add(certificate);
            }

            HasSchedule = Schedule.Count > 0;
            HasAvailableGroups = AvailableGroups.Count > 0;
            HasCertificates = Certificates.Count > 0;
            RefreshCommands();
        }
        catch (Exception ex)
        {
            SetStatus("Не удалось загрузить данные: " + ex.GetBaseException().Message, true);
        }
    }

    private bool CanExecuteEnroll(object? parameter) => IsNewStudent && parameter is GroupRow;

    private void ExecuteEnroll(object? parameter)
    {
        if (parameter is not GroupRow group)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == _session.Id);
            if (student is null)
            {
                SetStatus("Учётная запись студента не найдена.", true);
                return;
            }

            if (student.GroupId.HasValue)
            {
                SetStatus("Вы уже записаны в группу.", true);
                LoadData();
                return;
            }

            var targetGroup = context.Groups
                .AsNoTracking()
                .FirstOrDefault(g => g.GroupId == group.GroupId);

            if (targetGroup is null)
            {
                SetStatus("Выбранная группа уже удалена.", true);
                LoadData();
                return;
            }

            if (targetGroup.EndDate < DateTime.Today)
            {
                SetStatus("Эта группа уже завершила обучение.", true);
                return;
            }

            student.GroupId = targetGroup.GroupId;
            context.SaveChanges();

            LoadData();
            SetStatus($"Вы записаны в группу «{targetGroup.GroupName}».", false);
        }
        catch (Exception ex)
        {
            SetStatus("Не удалось записаться в группу: " + ex.GetBaseException().Message, true);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }
}
