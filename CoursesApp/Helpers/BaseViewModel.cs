using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CoursesApp.Helpers;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Перечитывает CanExecute у команд после изменения полей формы.
    /// </summary>
    protected static void RefreshCommands() => CommandManager.InvalidateRequerySuggested();
}
