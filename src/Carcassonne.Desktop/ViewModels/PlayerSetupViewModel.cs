using System.Windows.Input;
using Carcassonne.Desktop.Navigation;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Экран настройки партии.</summary>
public class PlayerSetupViewModel : ScreenViewModel
{
    /// <summary>Создаёт экран настройки партии.</summary>
    public PlayerSetupViewModel(INavigator navigator)
        : base("Настройка партии")
    {
        Back = ReactiveCommand.Create(navigator.ShowMainMenu);
    }

    /// <summary>Возврат в главное меню.</summary>
    public ICommand Back { get; }
}