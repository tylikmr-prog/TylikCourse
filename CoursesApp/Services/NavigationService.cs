using CoursesApp.Helpers;
using CoursesApp.Models;

namespace CoursesApp.Services;

public sealed class NavigationService : INavigationService
{
    private ViewModelFactory? _factory;
    private Action<BaseViewModel>? _setCurrent;

    public void Initialize(ViewModelFactory factory, Action<BaseViewModel> setCurrent)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _setCurrent = setCurrent ?? throw new ArgumentNullException(nameof(setCurrent));
    }

    public void NavigateToLogin() => Navigate(GetFactory().CreateLogin());

    public void NavigateToRegister() => Navigate(GetFactory().CreateRegister());

    public void NavigateToAdmin(UserSession session) => Navigate(GetFactory().CreateAdmin(session));

    public void NavigateToStudent(UserSession session) => Navigate(GetFactory().CreateStudent(session));

    public void NavigateToTeacher(UserSession session) => Navigate(GetFactory().CreateTeacher(session));

    private ViewModelFactory GetFactory() =>
        _factory ?? throw new InvalidOperationException("NavigationService не инициализирован.");

    private void Navigate(BaseViewModel viewModel)
    {
        if (_setCurrent is null)
        {
            throw new InvalidOperationException("NavigationService не инициализирован.");
        }

        _setCurrent(viewModel);
    }
}
