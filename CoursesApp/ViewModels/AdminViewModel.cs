using System.Windows;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly UserSession _session;

    private int _selectedSectionIndex;
    private string _statusMessage = string.Empty;
    private bool _statusIsError;

    private int _studentsCount;
    private int _teachersCount;
    private int _groupsCount;
    private int _coursesCount;
    private int _classroomsCount;
    private int _scheduleCount;
    private int _certificatesCount;

    public AdminViewModel(INavigationService navigation, UserSession session)
    {
        _navigation = navigation;
        _session = session;

        Sections = new List<AdminSection>
        {
            new("01", "Обзор"),
            new("02", "Группы"),
            new("03", "Студенты"),
            new("04", "Преподаватели"),
            new("05", "Курсы"),
            new("06", "Аудитории"),
            new("07", "Расписание"),
            new("08", "Сертификаты")
        };

        TimeSlots = BuildTimeSlots();

        LogoutCommand = new RelayCommand(_ => _navigation.NavigateToLogin());

        InitializeGroupCommands();
        InitializeStudentCommands();
        InitializeTeacherCommands();
        InitializeCourseCommands();
        InitializeClassroomCommands();
        InitializeScheduleCommands();
        InitializeCertificateCommands();

        LoadAll();
    }

    public string AdminName => _session.FullName;

    public string CurrentSectionTitle => Sections[SelectedSectionIndex].Title;

    public IReadOnlyList<AdminSection> Sections { get; }

    public IReadOnlyList<string> TimeSlots { get; }

    public int SelectedSectionIndex
    {
        get => _selectedSectionIndex;
        set
        {
            if (SetProperty(ref _selectedSectionIndex, value))
            {
                OnPropertyChanged(nameof(CurrentSectionTitle));
                RefreshCurrentSection();
            }
        }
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

    public int StudentsCount
    {
        get => _studentsCount;
        private set => SetProperty(ref _studentsCount, value);
    }

    public int TeachersCount
    {
        get => _teachersCount;
        private set => SetProperty(ref _teachersCount, value);
    }

    public int GroupsCount
    {
        get => _groupsCount;
        private set => SetProperty(ref _groupsCount, value);
    }

    public int CoursesCount
    {
        get => _coursesCount;
        private set => SetProperty(ref _coursesCount, value);
    }

    public int ClassroomsCount
    {
        get => _classroomsCount;
        private set => SetProperty(ref _classroomsCount, value);
    }

    public int ScheduleCount
    {
        get => _scheduleCount;
        private set => SetProperty(ref _scheduleCount, value);
    }

    public int CertificatesCount
    {
        get => _certificatesCount;
        private set => SetProperty(ref _certificatesCount, value);
    }

    public RelayCommand LogoutCommand { get; }

    private void LoadAll()
    {
        try
        {
            LoadOverview();
            LoadGroups();
            LoadStudents();
            LoadTeachers();
            LoadCourses();
            LoadClassrooms();
            LoadSchedule();
            LoadCertificates();
            LoadTeacherCourses();
        }
        catch (Exception ex)
        {
            SetStatus("Не удалось загрузить данные: " + ex.GetBaseException().Message, true);
        }
    }

    private void RefreshCurrentSection()
    {
        try
        {
            switch (SelectedSectionIndex)
            {
                case 0:
                    LoadOverview();
                    break;
                case 1:
                    LoadGroups();
                    break;
                case 2:
                    LoadStudents();
                    break;
                case 3:
                    LoadTeachers();
                    break;
                case 4:
                    LoadCourses();
                    break;
                case 5:
                    LoadClassrooms();
                    break;
                case 6:
                    LoadSchedule();
                    break;
                case 7:
                    LoadCertificates();
                    break;
            }
        }
        catch (Exception ex)
        {
            SetStatus("Не удалось обновить раздел: " + ex.GetBaseException().Message, true);
        }
    }

    private void LoadOverview()
    {
        using var context = new AppDbContext();

        StudentsCount = context.Students.Count();
        TeachersCount = context.Teachers.Count();
        GroupsCount = context.Groups.Count();
        CoursesCount = context.Courses.Count();
        ClassroomsCount = context.Classrooms.Count();
        ScheduleCount = context.Schedule.Count();
        CertificatesCount = context.Certificates.Count();
    }

    private static IReadOnlyList<string> BuildTimeSlots()
    {
        var result = new List<string>();
        for (var minutes = 8 * 60; minutes <= 20 * 60; minutes += 30)
        {
            result.Add(TimeSpan.FromMinutes(minutes).ToString(@"hh\:mm"));
        }

        return result;
    }

    private void SetStatus(string message, bool isError)
    {
        StatusMessage = message;
        StatusIsError = isError;
    }

    private void HandleException(Exception exception, string action)
    {
        SetStatus($"Не удалось {action}: {exception.GetBaseException().Message}", true);
    }

    private static bool Confirm(string message) =>
        MessageBox.Show(
            message,
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;
}
