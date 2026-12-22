using CoursesApp.Helpers;

namespace CoursesApp.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    private BaseViewModel? _currentViewModel;

    public BaseViewModel? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }
}
