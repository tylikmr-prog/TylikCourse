using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;

    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public LoginViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        LoginCommand = new RelayCommand(
            _ => ExecuteLogin(),
            _ => !string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(Password));
        GoToRegisterCommand = new RelayCommand(_ => _navigation.NavigateToRegister());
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

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public string DemoHint => "admin / 123  ·  student / 123  ·  teacher / 123";

    public RelayCommand LoginCommand { get; }
    public RelayCommand GoToRegisterCommand { get; }

    private void ExecuteLogin()
    {
        try
        {
            var login = Login.Trim();

            using var context = new AppDbContext();

            var admin = context.Admins
                .AsNoTracking()
                .FirstOrDefault(a => a.Login == login);

            if (admin is not null && PasswordHasher.Verify(Password, admin.PasswordHash))
            {
                _navigation.NavigateToAdmin(
                    new UserSession(admin.AdminId, admin.Login, admin.FullName, UserRole.Admin));
                return;
            }

            var student = context.Students
                .AsNoTracking()
                .FirstOrDefault(s => s.Login == login);

            if (student is not null && PasswordHasher.Verify(Password, student.PasswordHash))
            {
                _navigation.NavigateToStudent(
                    new UserSession(student.StudentId, student.Login, student.FullName, UserRole.Student));
                return;
            }

            var teacher = context.Teachers
                .AsNoTracking()
                .FirstOrDefault(t => t.Login == login);

            if (teacher is not null && PasswordHasher.Verify(Password, teacher.PasswordHash))
            {
                _navigation.NavigateToTeacher(
                    new UserSession(teacher.TeacherId, teacher.Login, teacher.FullName, UserRole.Teacher));
                return;
            }

            ErrorMessage = "Неверный логин или пароль.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Не удалось подключиться к базе данных: " + ex.GetBaseException().Message;
        }
    }
}
