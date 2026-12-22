using CoursesApp.Models;

namespace CoursesApp.Services;

/// <summary>
/// Навигация ViewModel-first: ViewModel не создаёт Page/UserControl напрямую,
/// а просит сервис перейти на нужный экран.
/// </summary>
public interface INavigationService
{
    void NavigateToLogin();
    void NavigateToRegister();
    void NavigateToAdmin(UserSession session);
    void NavigateToStudent(UserSession session);
    void NavigateToTeacher(UserSession session);
}
