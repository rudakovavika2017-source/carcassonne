using System.Windows.Input;
using Carcassonne.Core.Game;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Экран партии: панель хода и возврат в меню.</summary>
public class GameScreenViewModel : ScreenViewModel
{
    /// <summary>Создаёт экран партии с заданным составом.</summary>
    /// <param name="players">Игроки с цветами в порядке хода.</param>
    /// <param name="snapshot">Снимок партии для панели хода.</param>
    /// <param name="back">Возврат в главное меню.</param>
    public GameScreenViewModel(IReadOnlyList<GameRosterEntry> players, GameSnapshot snapshot, Action back)
        : base("Партия")
    {
        Panel = new TurnPanelViewModel(players, snapshot);
        Back = ReactiveCommand.Create(back);
    }

    /// <summary>Панель хода.</summary>
    public TurnPanelViewModel Panel { get; }

    /// <summary>Возврат в главное меню.</summary>
    public ICommand Back { get; }
}