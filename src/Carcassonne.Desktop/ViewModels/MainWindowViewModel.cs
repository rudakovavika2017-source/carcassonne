using Carcassonne.Desktop.Navigation;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Главное окно: хранит текущий экран и переключает их.</summary>
public class MainWindowViewModel : ReactiveObject, INavigator
{
    private readonly Action _exit;
    private ScreenViewModel _currentScreen;

    /// <summary>Создаёт окно, в котором «Выход» закрывает приложение.</summary>
    public MainWindowViewModel()
        : this(static () => System.Windows.Application.Current?.Shutdown())
    {
    }

    /// <summary>Создаёт окно с заданным действием выхода.</summary>
    public MainWindowViewModel(Action exit)
    {
        _exit = exit;
        _currentScreen = new MainMenuViewModel(this, exit);
    }

    /// <summary>Текущий экран.</summary>
    public ScreenViewModel CurrentScreen
    {
        get => _currentScreen;
        private set => this.RaiseAndSetIfChanged(ref _currentScreen, value);
    }

    /// <inheritdoc />
    public void ShowMainMenu() => CurrentScreen = new MainMenuViewModel(this, _exit);

    /// <inheritdoc />
    public void ShowPlayerSetup() => CurrentScreen = new PlayerSetupViewModel(this);

    /// <inheritdoc />
    public void ShowRules() => CurrentScreen = new RulesViewModel(this);

    /// <inheritdoc />
    public void ShowGame(IReadOnlyList<GameRosterEntry> players)
    {
        string[] names = [.. players.Select(entry => entry.Name)];
        CurrentScreen = new GameScreenViewModel(players, DemoPosition.CreateSession(names), ShowMainMenu);
    }
}