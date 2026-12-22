using CoursesApp.Models;
using CoursesApp.ViewModels;

namespace CoursesApp.Services;

/// <summary>
/// Фабрика ViewModel: единая точка создания экранов и внедрения зависимостей.
/// </summary>
public sealed class ViewModelFactory
{
    private readonly INavigationService _navigation;

    public ViewModelFactory(INavigationService navigation)
    {
        _navigation = navigation;
    }

    public LoginViewModel CreateLogin() => new(_navigation);

    public RegisterViewModel CreateRegister() => new(_navigation);

    public AdminViewModel CreateAdmin(UserSession session) => new(_navigation, session);

    public StudentViewModel CreateStudent(UserSession session) => new(_navigation, session);

    public TeacherViewModel CreateTeacher(UserSession session) => new(_navigation, session);
}
