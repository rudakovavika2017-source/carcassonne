using System.Windows.Input;
using Carcassonne.Application.Game;
using Carcassonne.Core.Board;
using Carcassonne.Core.Game;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

// Экран партии: поле, панель хода и возврат в меню.
public class GameScreenViewModel : ScreenViewModel
{
    private readonly IReadOnlyList<GameRosterEntry> _players;
    private readonly GameSession _session;
    private TurnPanelViewModel _panel;
    private FieldViewModel _field;

    public GameScreenViewModel(IReadOnlyList<GameRosterEntry> players, GameSession session, Action back)
        : base("Партия")
    {
        _players = players;
        _session = session;
        _panel = new TurnPanelViewModel(players, session.Snapshot());
        _field = new FieldViewModel(session.Snapshot(), PlaceTile);
        Back = ReactiveCommand.Create(back);
    }

    public event Action? Refreshed;

    public TurnPanelViewModel Panel
    {
        get => _panel;
        private set => this.RaiseAndSetIfChanged(ref _panel, value);
    }

    public FieldViewModel Field
    {
        get => _field;
        private set => this.RaiseAndSetIfChanged(ref _field, value);
    }

    public ICommand Back { get; }

    // Размещение выполняет партия, а экран потом собирает поле и панель заново по новому снимку.
    private void PlaceTile(TilePlacement placement)
    {
        if (!_session.PlaceTile(placement).IsSuccess)
            return;

        GameSnapshot snapshot = _session.Snapshot();
        Panel = new TurnPanelViewModel(_players, snapshot);
        Field = new FieldViewModel(snapshot, PlaceTile);
        Refreshed?.Invoke();
    }
}