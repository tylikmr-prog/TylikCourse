using System.Windows;
using CoursesApp.Data;
using CoursesApp.Services;
using CoursesApp.ViewModels;

namespace CoursesApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // Database.Migrate() создаёт базу (если её нет) и применяет все миграции.
            DbInitializer.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подготовить базу данных SQL Server.\n\n" +
                "Проверьте, что служба MSSQLSERVER запущена, а база TilikCourse доступна.\n\n" +
                ex.GetBaseException().Message,
                "TM.Prog — ошибка запуска",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var navigation = new NavigationService();
        var factory = new ViewModelFactory(navigation);
        var mainViewModel = new MainViewModel();

        navigation.Initialize(factory, viewModel => mainViewModel.CurrentViewModel = viewModel);

        var window = new MainWindow
        {
            DataContext = mainViewModel
        };

        MainWindow = window;
        window.Show();

        navigation.NavigateToLogin();
    }
}
