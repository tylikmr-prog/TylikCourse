using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private StudentRow? _selectedStudent;
    private GroupRow? _selectedGroupForStudent;
    private string _newStudentFullName = string.Empty;
    private string _newStudentLogin = string.Empty;
    private string _newStudentPassword = string.Empty;
    private string _newStudentBirthYear = "2005";
    private DateTime? _newStudentEnrollmentDate = DateTime.Today;

    public ObservableCollection<StudentRow> Students { get; } = new();

    public StudentRow? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            if (SetProperty(ref _selectedStudent, value))
            {
                RefreshCommands();
            }
        }
    }

    public GroupRow? SelectedGroupForStudent
    {
        get => _selectedGroupForStudent;
        set
        {
            if (SetProperty(ref _selectedGroupForStudent, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewStudentFullName
    {
        get => _newStudentFullName;
        set
        {
            if (SetProperty(ref _newStudentFullName, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewStudentLogin
    {
        get => _newStudentLogin;
        set
        {
            if (SetProperty(ref _newStudentLogin, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewStudentPassword
    {
        get => _newStudentPassword;
        set
        {
            if (SetProperty(ref _newStudentPassword, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewStudentBirthYear
    {
        get => _newStudentBirthYear;
        set
        {
            if (SetProperty(ref _newStudentBirthYear, value))
            {
                RefreshCommands();
            }
        }
    }

    public DateTime? NewStudentEnrollmentDate
    {
        get => _newStudentEnrollmentDate;
        set
        {
            if (SetProperty(ref _newStudentEnrollmentDate, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand CreateStudentCommand { get; private set; } = null!;
    public RelayCommand DeleteStudentCommand { get; private set; } = null!;
    public RelayCommand AssignStudentToGroupCommand { get; private set; } = null!;
    public RelayCommand RemoveStudentFromGroupCommand { get; private set; } = null!;
    public RelayCommand CompleteStudentCommand { get; private set; } = null!;
    public RelayCommand ReopenStudentCommand { get; private set; } = null!;

    private void InitializeStudentCommands()
    {
        CreateStudentCommand = new RelayCommand(_ => CreateStudent(), _ => CanCreateStudent());
        DeleteStudentCommand = new RelayCommand(_ => DeleteStudent(), _ => SelectedStudent is not null);
        AssignStudentToGroupCommand = new RelayCommand(
            _ => AssignStudentToGroup(),
            _ => SelectedStudent is not null && SelectedGroupForStudent is not null);
        RemoveStudentFromGroupCommand = new RelayCommand(
            _ => RemoveStudentFromGroup(),
            _ => SelectedStudent is not null && SelectedStudent.GroupId.HasValue);
        CompleteStudentCommand = new RelayCommand(
            _ => CompleteStudent(),
            _ => SelectedStudent is not null &&
                 SelectedStudent.GroupId.HasValue &&
                 !SelectedStudent.CompletionDate.HasValue);
        ReopenStudentCommand = new RelayCommand(
            _ => ReopenStudent(),
            _ => SelectedStudent is not null && SelectedStudent.CompletionDate.HasValue);
    }

    private void LoadStudents()
    {
        var selectedId = SelectedStudent?.StudentId;

        using var context = new AppDbContext();

        var rows = context.Students
            .AsNoTracking()
            .OrderBy(s => s.FullName)
            .Select(s => new StudentRow
            {
                StudentId = s.StudentId,
                FullName = s.FullName,
                Login = s.Login,
                BirthYear = s.BirthYear,
                EnrollmentDate = s.EnrollmentDate,
                CompletionDate = s.CompletionDate,
                GroupId = s.GroupId,
                GroupName = s.Group != null ? s.Group.GroupName : "не назначена",
                CourseName = s.Group != null ? s.Group.Course.CourseName : "—"
            })
            .ToList();

        Students.Clear();
        foreach (var row in rows)
        {
            Students.Add(row);
        }

        SelectedStudent = Students.FirstOrDefault(s => s.StudentId == selectedId);
    }

    private bool CanCreateStudent()
    {
        if (string.IsNullOrWhiteSpace(NewStudentFullName) ||
            string.IsNullOrWhiteSpace(NewStudentLogin) ||
            string.IsNullOrWhiteSpace(NewStudentPassword) ||
            !int.TryParse(NewStudentBirthYear, out var year) ||
            year < 1900 ||
            year > DateTime.Today.Year ||
            !NewStudentEnrollmentDate.HasValue)
        {
            return false;
        }

        return true;
    }

    private void CreateStudent()
    {
        if (!CanCreateStudent())
        {
            SetStatus("Заполните ФИО, логин, пароль, год рождения и дату поступления.", true);
            return;
        }

        try
        {
            var login = NewStudentLogin.Trim();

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

            var student = new Student
            {
                FullName = NewStudentFullName.Trim(),
                BirthYear = int.Parse(NewStudentBirthYear),
                EnrollmentDate = NewStudentEnrollmentDate!.Value.Date,
                Login = login,
                PasswordHash = PasswordHasher.Hash(NewStudentPassword)
            };

            context.Students.Add(student);
            context.SaveChanges();

            NewStudentFullName = string.Empty;
            NewStudentLogin = string.Empty;
            NewStudentPassword = string.Empty;
            NewStudentBirthYear = "2005";
            NewStudentEnrollmentDate = DateTime.Today;

            LoadStudents();
            SelectedStudent = Students.FirstOrDefault(s => s.StudentId == student.StudentId);
            LoadOverview();

            SetStatus($"Студент «{student.FullName}» добавлен.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "добавить студента");
        }
    }

    private void AssignStudentToGroup()
    {
        if (SelectedStudent is null || SelectedGroupForStudent is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == SelectedStudent.StudentId);
            if (student is null)
            {
                SetStatus("Студент не найден.", true);
                LoadStudents();
                return;
            }

            if (student.GroupId == SelectedGroupForStudent.GroupId)
            {
                SetStatus("Студент уже находится в этой группе.", false);
                return;
            }

            student.GroupId = SelectedGroupForStudent.GroupId;
            context.SaveChanges();

            var groupId = SelectedGroupForStudent.GroupId;

            LoadStudents();
            LoadGroups();
            SelectedGroupForStudent = Groups.FirstOrDefault(g => g.GroupId == groupId);
            LoadOverview();

            SetStatus($"Студент «{student.FullName}» распределён в группу «{SelectedGroupForStudent?.GroupName}».", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "распределить студента");
        }
    }

    private void RemoveStudentFromGroup()
    {
        if (SelectedStudent is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == SelectedStudent.StudentId);
            if (student is null)
            {
                SetStatus("Студент не найден.", true);
                LoadStudents();
                return;
            }

            if (!student.GroupId.HasValue)
            {
                SetStatus("Студент уже не привязан к группе.", false);
                return;
            }

            student.GroupId = null;
            context.SaveChanges();

            LoadStudents();
            LoadGroups();
            LoadOverview();

            SetStatus($"Студент «{student.FullName}» исключён из группы.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "исключить студента из группы");
        }
    }

    private void CompleteStudent()
    {
        if (SelectedStudent is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == SelectedStudent.StudentId);
            if (student is null)
            {
                SetStatus("Студент не найден.", true);
                LoadStudents();
                return;
            }

            if (!student.GroupId.HasValue)
            {
                SetStatus("Студент не распределён в группу.", true);
                return;
            }

            student.CompletionDate = DateTime.Today;
            context.SaveChanges();

            LoadStudents();
            LoadOverview();

            SetStatus($"Обучение студента «{student.FullName}» завершено.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "завершить обучение");
        }
    }

    private void ReopenStudent()
    {
        if (SelectedStudent is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == SelectedStudent.StudentId);
            if (student is null)
            {
                SetStatus("Студент не найден.", true);
                LoadStudents();
                return;
            }

            student.CompletionDate = null;
            context.SaveChanges();

            LoadStudents();
            LoadOverview();

            SetStatus($"Студент «{student.FullName}» снова обучается.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "возобновить обучение");
        }
    }

    private void DeleteStudent()
    {
        if (SelectedStudent is null)
        {
            return;
        }

        if (!Confirm($"Удалить студента «{SelectedStudent.FullName}»? Действие нельзя отменить."))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students.FirstOrDefault(s => s.StudentId == SelectedStudent.StudentId);
            if (student is null)
            {
                SetStatus("Студент уже удалён.", true);
                LoadStudents();
                return;
            }

            context.Students.Remove(student);
            context.SaveChanges();

            LoadStudents();
            LoadGroups();
            LoadCertificates();
            LoadOverview();

            SetStatus("Студент удалён.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить студента (возможно, у него есть сертификаты)");
        }
    }
}
