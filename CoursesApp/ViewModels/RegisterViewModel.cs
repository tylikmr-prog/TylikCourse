using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;

namespace CoursesApp.ViewModels;

public sealed class RegisterViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    private string _fullName = string.Empty;
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _selectedRole = "Студент";
    private string _birthYear = "2005";
    private string _errorMessage = string.Empty;

    public RegisterViewModel(INavigationService navigation)
    {
        _navigation = navigation;

        RegisterCommand = new RelayCommand(
            _ => ExecuteRegister(),
            _ => !string.IsNullOrWhiteSpace(FullName) &&
                 !string.IsNullOrWhiteSpace(Login) &&
                 !string.IsNullOrWhiteSpace(Password));

        BackCommand = new RelayCommand(_ => _navigation.NavigateToLogin());
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (SetProperty(ref _fullName, value))
            {
                ErrorMessage = string.Empty;
                RefreshCommands();
            }
        }
    }

    public string Login
    {
        get => _login;
        set
        {
            if (SetProperty(ref _login, value))
            {
                ErrorMessage = string.Empty;
                RefreshCommands();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ErrorMessage = string.Empty;
                RefreshCommands();
            }
        }
    }

    public string SelectedRole
    {
        get => _selectedRole;
        set
        {
            if (SetProperty(ref _selectedRole, value))
            {
                OnPropertyChanged(nameof(IsStudentRole));
            }
        }
    }

    public string BirthYear
    {
        get => _birthYear;
        set
        {
            if (SetProperty(ref _birthYear, value))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public IReadOnlyList<string> Roles { get; } = new[] { "Студент", "Преподаватель" };

    public bool IsStudentRole => SelectedRole == "Студент";

    public RelayCommand RegisterCommand { get; }
    public RelayCommand BackCommand { get; }

    private void ExecuteRegister()
    {
        try
        {
            var login = Login.Trim();
            var fullName = FullName.Trim();

            using var context = new AppDbContext();

            var loginTaken =
                context.Admins.Any(a => a.Login == login) ||
                context.Students.Any(s => s.Login == login) ||
                context.Teachers.Any(t => t.Login == login);

            if (loginTaken)
            {
                ErrorMessage = "Такой логин уже занят.";
                return;
            }

            if (IsStudentRole)
            {
                if (!int.TryParse(BirthYear, out var year) || year < 1900 || year > DateTime.Today.Year)
                {
                    ErrorMessage = "Укажите корректный год рождения (например, 2005).";
                    return;
                }

                var student = new Student
                {
                    FullName = fullName,
                    BirthYear = year,
                    EnrollmentDate = DateTime.Today,
                    Login = login,
                    PasswordHash = PasswordHasher.Hash(Password)
                };

                context.Students.Add(student);
                context.SaveChanges();

                _navigation.NavigateToStudent(
                    new UserSession(student.StudentId, student.Login, student.FullName, UserRole.Student));
            }
            else
            {
                var teacher = new Teacher
                {
                    FullName = fullName,
                    Login = login,
                    PasswordHash = PasswordHasher.Hash(Password)
                };

                context.Teachers.Add(teacher);
                context.SaveChanges();

                _navigation.NavigateToTeacher(
                    new UserSession(teacher.TeacherId, teacher.Login, teacher.FullName, UserRole.Teacher));
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Не удалось создать аккаунт: " + ex.GetBaseException().Message;
        }
    }
}
