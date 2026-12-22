using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private CourseRow? _selectedCourse;
    private string _newCourseName = string.Empty;
    private string _newCourseDescription = string.Empty;
    private string _newCourseDurationHours = "48";

    public ObservableCollection<CourseRow> Courses { get; } = new();

    public CourseRow? SelectedCourse
    {
        get => _selectedCourse;
        set
        {
            if (SetProperty(ref _selectedCourse, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewCourseName
    {
        get => _newCourseName;
        set
        {
            if (SetProperty(ref _newCourseName, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewCourseDescription
    {
        get => _newCourseDescription;
        set
        {
            if (SetProperty(ref _newCourseDescription, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewCourseDurationHours
    {
        get => _newCourseDurationHours;
        set
        {
            if (SetProperty(ref _newCourseDurationHours, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand CreateCourseCommand { get; private set; } = null!;
    public RelayCommand DeleteCourseCommand { get; private set; } = null!;

    private void InitializeCourseCommands()
    {
        CreateCourseCommand = new RelayCommand(_ => CreateCourse(), _ => CanCreateCourse());
        DeleteCourseCommand = new RelayCommand(_ => DeleteCourse(), _ => SelectedCourse is not null);
    }

    private void LoadCourses()
    {
        var selectedId = SelectedCourse?.CourseId;

        using var context = new AppDbContext();

        var rows = context.Courses
            .AsNoTracking()
            .OrderBy(c => c.CourseName)
            .Select(c => new CourseRow
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Description = c.Description,
                DurationHours = c.DurationHours,
                GroupsCount = c.Groups.Count
            })
            .ToList();

        var teacherNames = context.TeacherCourses
            .AsNoTracking()
            .Select(tc => new
            {
                tc.CourseId,
                TeacherName = tc.Teacher.FullName
            })
            .ToList()
            .GroupBy(x => x.CourseId)
            .ToDictionary(
                g => g.Key,
                g => string.Join(", ", g.Select(x => x.TeacherName).OrderBy(n => n)));

        foreach (var row in rows)
        {
            row.TeachersDisplay = teacherNames.TryGetValue(row.CourseId, out var names) ? names : "—";
        }

        Courses.Clear();
        foreach (var row in rows)
        {
            Courses.Add(row);
        }

        SelectedCourse = Courses.FirstOrDefault(c => c.CourseId == selectedId);
    }

    private bool CanCreateCourse() =>
        !string.IsNullOrWhiteSpace(NewCourseName) &&
        int.TryParse(NewCourseDurationHours, out var hours) &&
        hours > 0;

    private void CreateCourse()
    {
        if (!CanCreateCourse())
        {
            SetStatus("Укажите название курса и положительную длительность в часах.", true);
            return;
        }

        try
        {
            var name = NewCourseName.Trim();

            using var context = new AppDbContext();

            if (context.Courses.Any(c => c.CourseName == name))
            {
                SetStatus("Курс с таким названием уже существует.", true);
                return;
            }

            var course = new Course
            {
                CourseName = name,
                Description = NewCourseDescription.Trim(),
                DurationHours = int.Parse(NewCourseDurationHours)
            };

            context.Courses.Add(course);
            context.SaveChanges();

            NewCourseName = string.Empty;
            NewCourseDescription = string.Empty;
            NewCourseDurationHours = "48";

            LoadCourses();
            SelectedCourse = Courses.FirstOrDefault(c => c.CourseId == course.CourseId);
            LoadOverview();

            SetStatus($"Курс «{course.CourseName}» создан.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "создать курс");
        }
    }

    private void DeleteCourse()
    {
        if (SelectedCourse is null)
        {
            return;
        }

        if (!Confirm($"Удалить курс «{SelectedCourse.CourseName}»?"))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var course = context.Courses.FirstOrDefault(c => c.CourseId == SelectedCourse.CourseId);
            if (course is null)
            {
                SetStatus("Курс уже удалён.", true);
                LoadCourses();
                return;
            }

            context.Courses.Remove(course);
            context.SaveChanges();

            LoadCourses();
            LoadTeachers();
            LoadGroups();
            LoadCertificates();
            LoadOverview();

            SetStatus("Курс удалён.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить курс (возможно, с ним связаны группы или сертификаты)");
        }
    }
}
