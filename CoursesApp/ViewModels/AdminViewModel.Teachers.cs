using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private TeacherRow? _selectedTeacher;
    private CourseRow? _selectedTeacherCourse;
    private CourseRow? _selectedCourseForTeacher;
    private string _newTeacherFullName = string.Empty;
    private string _newTeacherLogin = string.Empty;
    private string _newTeacherPassword = string.Empty;

    public ObservableCollection<TeacherRow> Teachers { get; } = new();
    public ObservableCollection<CourseRow> TeacherCourses { get; } = new();

    public TeacherRow? SelectedTeacher
    {
        get => _selectedTeacher;
        set
        {
            if (SetProperty(ref _selectedTeacher, value))
            {
                LoadTeacherCourses();
                RefreshCommands();
            }
        }
    }

    public CourseRow? SelectedTeacherCourse
    {
        get => _selectedTeacherCourse;
        set
        {
            if (SetProperty(ref _selectedTeacherCourse, value))
            {
                RefreshCommands();
            }
        }
    }

    public CourseRow? SelectedCourseForTeacher
    {
        get => _selectedCourseForTeacher;
        set
        {
            if (SetProperty(ref _selectedCourseForTeacher, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewTeacherFullName
    {
        get => _newTeacherFullName;
        set
        {
            if (SetProperty(ref _newTeacherFullName, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewTeacherLogin
    {
        get => _newTeacherLogin;
        set
        {
            if (SetProperty(ref _newTeacherLogin, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewTeacherPassword
    {
        get => _newTeacherPassword;
        set
        {
            if (SetProperty(ref _newTeacherPassword, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand CreateTeacherCommand { get; private set; } = null!;
    public RelayCommand DeleteTeacherCommand { get; private set; } = null!;
    public RelayCommand AddTeacherCourseCommand { get; private set; } = null!;
    public RelayCommand RemoveTeacherCourseCommand { get; private set; } = null!;

    private void InitializeTeacherCommands()
    {
        CreateTeacherCommand = new RelayCommand(_ => CreateTeacher(), _ => CanCreateTeacher());
        DeleteTeacherCommand = new RelayCommand(_ => DeleteTeacher(), _ => SelectedTeacher is not null);
        AddTeacherCourseCommand = new RelayCommand(
            _ => AddTeacherCourse(),
            _ => SelectedTeacher is not null && SelectedCourseForTeacher is not null);
        RemoveTeacherCourseCommand = new RelayCommand(
            _ => RemoveTeacherCourse(),
            _ => SelectedTeacher is not null && SelectedTeacherCourse is not null);
    }

    private void LoadTeachers()
    {
        var selectedId = SelectedTeacher?.TeacherId;

        using var context = new AppDbContext();

        var rows = context.Teachers
            .AsNoTracking()
            .OrderBy(t => t.FullName)
            .Select(t => new TeacherRow
            {
                TeacherId = t.TeacherId,
                FullName = t.FullName,
                Login = t.Login,
                GroupsCount = t.CuratedGroups.Count
            })
            .ToList();

        var courseNames = context.TeacherCourses
            .AsNoTracking()
            .Select(tc => new
            {
                tc.TeacherId,
                CourseName = tc.Course.CourseName
            })
            .ToList()
            .GroupBy(x => x.TeacherId)
            .ToDictionary(
                g => g.Key,
                g => string.Join(", ", g.Select(x => x.CourseName).OrderBy(n => n)));

        foreach (var row in rows)
        {
            row.CoursesDisplay = courseNames.TryGetValue(row.TeacherId, out var names) ? names : "—";
        }

        Teachers.Clear();
        foreach (var row in rows)
        {
            Teachers.Add(row);
        }

        SelectedTeacher = Teachers.FirstOrDefault(t => t.TeacherId == selectedId);
    }

    private void LoadTeacherCourses()
    {
        try
        {
            if (SelectedTeacher is null)
            {
                TeacherCourses.Clear();
                SelectedTeacherCourse = null;
                return;
            }

            var selectedCourseId = SelectedTeacherCourse?.CourseId;

            using var context = new AppDbContext();

            var rows = context.TeacherCourses
                .AsNoTracking()
                .Where(tc => tc.TeacherId == SelectedTeacher.TeacherId)
                .OrderBy(tc => tc.Course.CourseName)
                .Select(tc => new CourseRow
                {
                    CourseId = tc.CourseId,
                    CourseName = tc.Course.CourseName,
                    Description = tc.Course.Description,
                    DurationHours = tc.Course.DurationHours
                })
                .ToList();

            TeacherCourses.Clear();
            foreach (var row in rows)
            {
                TeacherCourses.Add(row);
            }

            SelectedTeacherCourse = TeacherCourses.FirstOrDefault(c => c.CourseId == selectedCourseId);
        }
        catch (Exception ex)
        {
            HandleException(ex, "загрузить курсы преподавателя");
        }
    }

    private bool CanCreateTeacher() =>
        !string.IsNullOrWhiteSpace(NewTeacherFullName) &&
        !string.IsNullOrWhiteSpace(NewTeacherLogin) &&
        !string.IsNullOrWhiteSpace(NewTeacherPassword);

    private void CreateTeacher()
    {
        if (!CanCreateTeacher())
        {
            SetStatus("Заполните ФИО, логин и пароль преподавателя.", true);
            return;
        }

        try
        {
            var login = NewTeacherLogin.Trim();

            using var context = new AppDbContext();

            var loginTaken =
                context.Admins.Any(a => a.Login == login) ||
                context.Students.Any(s => s.Login == login) ||
                context.Teachers.Any(t => t.Login == login);

            if (loginTaken)
            {
                SetStatus("Такой логин уже занят.", true);
                return;
            }

            var teacher = new Teacher
            {
                FullName = NewTeacherFullName.Trim(),
                Login = login,
                PasswordHash = PasswordHasher.Hash(NewTeacherPassword)
            };

            context.Teachers.Add(teacher);
            context.SaveChanges();

            NewTeacherFullName = string.Empty;
            NewTeacherLogin = string.Empty;
            NewTeacherPassword = string.Empty;

            LoadTeachers();
            SelectedTeacher = Teachers.FirstOrDefault(t => t.TeacherId == teacher.TeacherId);
            LoadOverview();

            SetStatus($"Преподаватель «{teacher.FullName}» добавлен.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "добавить преподавателя");
        }
    }

    private void DeleteTeacher()
    {
        if (SelectedTeacher is null)
        {
            return;
        }

        if (!Confirm($"Удалить преподавателя «{SelectedTeacher.FullName}»?"))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var teacher = context.Teachers.FirstOrDefault(t => t.TeacherId == SelectedTeacher.TeacherId);
            if (teacher is null)
            {
                SetStatus("Преподаватель уже удалён.", true);
                LoadTeachers();
                return;
            }

            context.Teachers.Remove(teacher);
            context.SaveChanges();

            LoadTeachers();
            LoadCourses();
            LoadGroups();
            LoadSchedule();
            LoadOverview();

            SetStatus("Преподаватель удалён.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить преподавателя (возможно, он ведёт группы или занятия)");
        }
    }

    private void AddTeacherCourse()
    {
        if (SelectedTeacher is null || SelectedCourseForTeacher is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var exists = context.TeacherCourses.Any(tc =>
                tc.TeacherId == SelectedTeacher.TeacherId &&
                tc.CourseId == SelectedCourseForTeacher.CourseId);

            if (exists)
            {
                SetStatus("Этот курс уже назначен преподавателю.", false);
                return;
            }

            var selectedTeacherId = SelectedTeacher.TeacherId;
            var selectedCourseName = SelectedCourseForTeacher.CourseName;

            context.TeacherCourses.Add(new TeacherCourse
            {
                TeacherId = selectedTeacherId,
                CourseId = SelectedCourseForTeacher.CourseId
            });
            context.SaveChanges();

            LoadTeacherCourses();
            LoadTeachers();
            SelectedTeacher = Teachers.FirstOrDefault(t => t.TeacherId == selectedTeacherId);
            LoadCourses();

            SetStatus($"Курс «{selectedCourseName}» назначен преподавателю.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "назначить курс преподавателю");
        }
    }

    private void RemoveTeacherCourse()
    {
        if (SelectedTeacher is null || SelectedTeacherCourse is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var teacherId = SelectedTeacher.TeacherId;
            var courseId = SelectedTeacherCourse.CourseId;

            var usedAsCurator = context.Groups.Any(g =>
                g.CuratorTeacherId == teacherId && g.CourseId == courseId);

            var usedInSchedule = context.Schedule.Any(s =>
                s.TeacherId == teacherId && s.Group.CourseId == courseId);

            if (usedAsCurator || usedInSchedule)
            {
                SetStatus("Нельзя снять курс: преподаватель уже назначен куратором или ведёт занятия по этому курсу.", true);
                return;
            }

            var teacherCourse = context.TeacherCourses.FirstOrDefault(tc =>
                tc.TeacherId == teacherId && tc.CourseId == courseId);

            if (teacherCourse is null)
            {
                SetStatus("Курс уже не назначен преподавателю.", false);
                LoadTeacherCourses();
                return;
            }

            context.TeacherCourses.Remove(teacherCourse);
            context.SaveChanges();

            LoadTeacherCourses();
            LoadTeachers();
            SelectedTeacher = Teachers.FirstOrDefault(t => t.TeacherId == teacherId);
            LoadCourses();

            SetStatus("Курс снят с преподавателя.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "снять курс с преподавателя");
        }
    }
}
