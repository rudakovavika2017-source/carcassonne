using System.Windows.Input;
using Carcassonne.Core.Game;
using Carcassonne.Core.Players;
using Carcassonne.Core.Tiles;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Панель хода: кто ходит, какой шаг, счёт и запас фигурок.</summary>
public class TurnPanelViewModel : ReactiveObject
{
    private readonly GameSnapshot _snapshot;

    /// <summary>Создаёт панель по снимку партии и составу игроков.</summary>
    /// <param name="players">Игроки с выбранными цветами в порядке хода.</param>
    /// <param name="snapshot">Снимок партии, из которого берутся фаза, счёт и фигурки.</param>
    public TurnPanelViewModel(IReadOnlyList<GameRosterEntry> players, GameSnapshot snapshot)
    {
        _snapshot = snapshot;
        Rows = BuildRows(players, snapshot);

        ActivePlayer = Rows[snapshot.CurrentPlayerIndex];
        PhaseNumber = (int)snapshot.Phase + 1;
        PhaseTitle = DescribePhase(snapshot.Phase);
        PhaseHint = DescribeHint(snapshot.Phase);
        Steps = BuildSteps(PhaseNumber);
        FreeMeeples = ActivePlayer.MeeplesLeft;
        Tile = snapshot.CurrentTile ?? PlacedTile(snapshot);
        DeckCount = snapshot.DrawPile.Count;

        PlaceTile = ReactiveCommand.Create(static () => { }, this.WhenAnyValue(panel => panel.CanPlaceTile));
        PlaceMeeple = ReactiveCommand.Create(static () => { }, this.WhenAnyValue(panel => panel.CanPlaceMeeple));
        SkipMeeple = ReactiveCommand.Create(static () => { }, this.WhenAnyValue(panel => panel.CanSkipMeeple));
        EndTurn = ReactiveCommand.Create(static () => { }, this.WhenAnyValue(panel => panel.CanEndTurn));
    }

    /// <summary>Строки таблицы счёта в порядке хода.</summary>
    public IReadOnlyList<PlayerScoreRow> Rows { get; }

    /// <summary>Игрок, который ходит сейчас.</summary>
    public PlayerScoreRow ActivePlayer { get; }

    /// <summary>Номер шага хода: 1, 2 или 3.</summary>
    public int PhaseNumber { get; }

    /// <summary>Сколько всего шагов в ходу.</summary>
    public int PhaseCount => 3;

    /// <summary>Что нужно сделать на этом шаге.</summary>
    public string PhaseTitle { get; }

    /// <summary>Короткое пояснение к текущему шагу.</summary>
    public string PhaseHint { get; }

    /// <summary>Три точки указателя шагов хода.</summary>
    public IReadOnlyList<PhaseStep> Steps { get; }

    /// <summary>Сколько фигурок у активного игрока в запасе.</summary>
    public int FreeMeeples { get; }

    /// <summary>Плитка этого хода: в руке до выкладывания, дальше — уже выложенная.</summary>
    public TileDefinition? Tile { get; }

    /// <summary>Сколько плиток осталось в колоде.</summary>
    public int DeckCount { get; }

    /// <summary>Поставить плитку: доступно на первом шаге.</summary>
    public ICommand PlaceTile { get; }

    /// <summary>Поставить фигурку: доступно на втором шаге, когда есть куда ставить.</summary>
    public ICommand PlaceMeeple { get; }

    /// <summary>Пропустить установку фигурки: доступно на втором шаге.</summary>
    public ICommand SkipMeeple { get; }

    /// <summary>Закончить ход: доступно на третьем шаге.</summary>
    public ICommand EndTurn { get; }

    /// <summary>На первом шаге выкладывают плитку.</summary>
    public bool CanPlaceTile => _snapshot.Phase == TurnPhase.PlaceTile;

    /// <summary>Фигурку ставят на втором шаге, если есть свободные фигурки и участки.</summary>
    public bool CanPlaceMeeple =>
        _snapshot.Phase == TurnPhase.PlaceMeeple &&
        FreeMeeples > 0 &&
        _snapshot.FindAvailableMeeplePlacements().Count > 0;

    /// <summary>Пропустить установку можно только на втором шаге.</summary>
    public bool CanSkipMeeple => _snapshot.Phase == TurnPhase.PlaceMeeple;

    /// <summary>Завершить ход можно на третьем шаге.</summary>
    public bool CanEndTurn => _snapshot.Phase == TurnPhase.PassTurn;

    // Третий шаг назван по правилам: подсчёт очков входит в него.
    private static string DescribePhase(TurnPhase phase) => phase switch
    {
        TurnPhase.PlaceTile => "Выложить плитку",
        TurnPhase.PlaceMeeple => "Поставить или пропустить фигурку",
        TurnPhase.PassTurn => "Начислить очки и передать ход",
        _ => TurnPhaseDescription.Describe(phase)
    };

    private static string DescribeHint(TurnPhase phase) => phase switch
    {
        TurnPhase.PlaceTile => "Выбери место и поворот плитки",
        TurnPhase.PlaceMeeple => "Фигурку можно поставить или пропустить",
        TurnPhase.PassTurn => "Очки начислятся, и ход перейдёт дальше",
        _ => string.Empty
    };

    private static IReadOnlyList<PhaseStep> BuildSteps(int phaseNumber)
    {
        var steps = new List<PhaseStep>(3);

        for (int number = 1; number <= 3; number++)
            steps.Add(new PhaseStep(number, IsReached: number <= phaseNumber, IsCurrent: number == phaseNumber));

        return steps.AsReadOnly();
    }

    // На шаге установки фигурки плитка уже лежит на поле, поэтому берём её из клетки хода.
    private static TileDefinition? PlacedTile(GameSnapshot snapshot) =>
        snapshot.PlacedTilePosition is { } position && snapshot.Board.TryGetValue(position, out TileDefinition? tile)
            ? tile
            : null;

    private static IReadOnlyList<PlayerScoreRow> BuildRows(
        IReadOnlyList<GameRosterEntry> players,
        GameSnapshot snapshot)
    {
        var rows = new List<PlayerScoreRow>(snapshot.Players.Count);

        for (int index = 0; index < snapshot.Players.Count; index++)
        {
            Player player = snapshot.Players[index];
            GameRosterEntry? entry = players.FirstOrDefault(item => item.Name == player.Id);
            int onBoard = snapshot.Meeples.Count(meeple => meeple.PlayerId == player.Id);

            rows.Add(new PlayerScoreRow(
                Number: index + 1,
                Name: player.Id,
                Color: entry?.Color ?? PlayerPalette.All[0],
                Score: snapshot.Scores.TryGetValue(player.Id, out int score) ? score : 0,
                MeeplesLeft: Math.Max(0, player.MeepleSupply - onBoard),
                IsActive: index == snapshot.CurrentPlayerIndex));
        }

        return rows.AsReadOnly();
    }
}