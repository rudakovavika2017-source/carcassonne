using System.Windows.Input;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Экран партии: состав игроков в порядке хода.</summary>
public class GameScreenViewModel : ScreenViewModel
{
    /// <summary>Создаёт экран партии с заданным составом.</summary>
    /// <param name="players">Игроки в порядке хода.</param>
    /// <param name="meepleSupply">Сколько фигурок получает каждый игрок.</param>
    /// <param name="back">Возврат в главное меню.</param>
    public GameScreenViewModel(IReadOnlyList<GameRosterEntry> players, int meepleSupply, Action back)
        : base("Партия")
    {
        Players = players;
        MeepleSupply = meepleSupply;
        Back = ReactiveCommand.Create(back);
    }

    /// <summary>Игроки в порядке хода.</summary>
    public IReadOnlyList<GameRosterEntry> Players { get; }

    /// <summary>Сколько фигурок получает каждый игрок.</summary>
    public int MeepleSupply { get; }

    /// <summary>Возврат в главное меню.</summary>
    public ICommand Back { get; }
}