using System.Windows.Input;
using Carcassonne.Core.Board;
using Carcassonne.Core.Game;
using Carcassonne.Core.Tiles;
using ReactiveUI;

namespace Carcassonne.Desktop.ViewModels;

// Поле партии: плитки на столе, поворот плитки хода и клетки, куда она встаёт.
public class FieldViewModel : ReactiveObject
{
    private static readonly int[] Rotations = [0, 90, 180, 270];

    private readonly GameSnapshot _snapshot;
    private readonly Action<TilePlacement> _placeTile;
    private readonly int _layouts;
    private BoardPosition? _selectedCell;
    private int _rotation;

    public FieldViewModel(GameSnapshot snapshot, Action<TilePlacement> placeTile)
    {
        _snapshot = snapshot;
        _placeTile = placeTile;
        Placements = snapshot.FindLegalPlacements();
        _layouts = CountLayouts();

        // Плитка сразу показывается в том повороте, в котором её есть куда положить.
        _rotation = FittingRotation();

        PlaceTile = ReactiveCommand.Create(PlaceSelected, this.WhenAnyValue(field => field.HasSelection));
        RotateTile = ReactiveCommand.Create(Rotate, this.WhenAnyValue(field => field.CanRotate));
    }

    public event Action? Redraw;

    public IReadOnlyDictionary<BoardPosition, TileDefinition> Tiles => _snapshot.Board;

    public TileDefinition? Tile => _snapshot.CurrentTile;

    // В руке это повёрнутая плитка хода, после размещения — уже выложенная.
    public TileDefinition? RotatedTile => _snapshot.CurrentTile is { } tile
        ? TileRotation.Rotate(tile, _rotation)
        : PlacedTile;

    public int Rotation => _rotation;

    public IReadOnlyList<TilePlacement> Placements { get; }

    public IReadOnlyList<BoardPosition> Cells =>
        [.. Placements.Where(placement => placement.RotationDegrees == _rotation).Select(placement => placement.Position)];

    public BoardPosition? PlacedCell => _snapshot.PlacedTilePosition;

    public TilePlacement? Selected =>
        _selectedCell is BoardPosition cell ? new TilePlacement(cell, _rotation) : null;

    public bool HasSelection => _selectedCell is not null;

    public bool CanRotate => _layouts > 1;

    public string PlacementText => Selected switch
    {
        { } placement => $"Клетка ({placement.Position.X}, {placement.Position.Y}), поворот {placement.RotationDegrees}°",
        null when _snapshot.PlacedTilePosition is { } placed => $"Плитка выложена: ({placed.X}, {placed.Y})",
        null when Cells.Count == 0 => $"Поворот {_rotation}° — некуда поставить",
        null when CanRotate => $"Поворот {_rotation}° — выбери клетку",
        null when _snapshot.CurrentTile is not null => "Выбери клетку",
        _ => string.Empty
    };

    public ICommand PlaceTile { get; }

    public ICommand RotateTile { get; }

    public void Select(BoardPosition cell)
    {
        if (!Cells.Contains(cell))
        {
            if (_selectedCell is null)
                return;

            _selectedCell = null;
        }
        else
        {
            _selectedCell = cell;
        }

        NotifySelection();
    }

    public void Rotate()
    {
        if (!CanRotate)
            return;

        _rotation = (_rotation + 90) % 360;

        // Клетки сменились, поэтому прежний выбор мог перестать подходить.
        if (_selectedCell is BoardPosition cell && !Cells.Contains(cell))
            _selectedCell = null;

        NotifySelection();
    }

    // Поворот, в котором плитку есть куда положить; 0, если такого нет.
    private int FittingRotation()
    {
        int[] fitting = [.. Placements.Select(placement => placement.RotationDegrees).Distinct().Order()];
        return fitting.Contains(0) ? 0 : fitting.FirstOrDefault();
    }

    // Сколько разных рисунков дают четыре поворота плитки.
    private int CountLayouts()
    {
        if (_snapshot.CurrentTile is not { } tile)
            return 0;

        var layouts = new HashSet<string>(StringComparer.Ordinal);
        foreach (int angle in Rotations)
            layouts.Add(LayoutSignature(TileRotation.Rotate(tile, angle)));

        return layouts.Count;
    }

    // Подпись рисунка: по ней видно, разные ли два поворота.
    private static string LayoutSignature(TileDefinition tile)
    {
        var features = tile.Features
            .Select(feature => $"{(int)feature.Type}{(feature.HasPennant ? "+" : "-")}[" +
                string.Join(",", feature.Exits.Select(exit => $"{(int)exit.Side}/{(int)exit.Slot}").Order()) + "]")
            .Order(StringComparer.Ordinal);

        return $"{tile.GetSide(TileSide.North)}|{tile.GetSide(TileSide.East)}|" +
            $"{tile.GetSide(TileSide.South)}|{tile.GetSide(TileSide.West)}::{string.Join(" ", features)}";
    }

    private TileDefinition? PlacedTile =>
        _snapshot.PlacedTilePosition is { } cell && _snapshot.Board.TryGetValue(cell, out TileDefinition? tile)
            ? tile
            : null;

    private void PlaceSelected()
    {
        if (Selected is TilePlacement placement)
            _placeTile(placement);
    }

    private void NotifySelection()
    {
        this.RaisePropertyChanged(nameof(Selected));
        this.RaisePropertyChanged(nameof(HasSelection));
        this.RaisePropertyChanged(nameof(CanRotate));
        this.RaisePropertyChanged(nameof(RotatedTile));
        this.RaisePropertyChanged(nameof(Cells));
        this.RaisePropertyChanged(nameof(PlacementText));
        Redraw?.Invoke();
    }
}