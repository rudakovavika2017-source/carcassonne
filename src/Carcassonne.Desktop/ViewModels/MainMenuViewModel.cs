using System.Windows.Input;
using Carcassonne.Desktop.Navigation;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Главное меню.</summary>
public class MainMenuViewModel : ScreenViewModel
{
    /// <summary>Создаёт меню, которое переключает экраны через <paramref name="navigator"/>.</summary>
    /// <param name="navigator">Переключатель экранов.</param>
    /// <param name="exit">Выход из приложения.</param>
    public MainMenuViewModel(INavigator navigator, Action exit)
        : base("Каркассон")
    {
        StartNewGame = ReactiveCommand.Create(navigator.ShowPlayerSetup);
        ShowRules = ReactiveCommand.Create(navigator.ShowRules);
        Exit = ReactiveCommand.Create(exit);
    }

    /// <summary>Начать новую партию.</summary>
    public ICommand StartNewGame { get; }

    /// <summary>Открыть правила игры.</summary>
    public ICommand ShowRules { get; }

    /// <summary>Закрыть приложение.</summary>
    public ICommand Exit { get; }
}