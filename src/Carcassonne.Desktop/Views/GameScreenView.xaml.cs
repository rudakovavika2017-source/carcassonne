using System.Windows.Controls;
using Carcassonne.Core.Board;
using Carcassonne.Core.Tiles;
using Carcassonne.Desktop.ViewModels;

namespace Carcassonne.Desktop.Views;

public partial class GameScreenView : UserControl
{
    private GameScreenViewModel? screen;
    private FieldViewModel? field;

    public GameScreenView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Attach();
    }

    private void Attach()
    {
        if (screen is not null)
            screen.Refreshed -= ShowScreen;

        if (field is not null)
            field.Redraw -= ShowField;

        Board.CellSelected -= SelectCell;

        screen = DataContext as GameScreenViewModel;
        if (screen is null)
        {
            field = null;
            return;
        }

        screen.Refreshed += ShowScreen;
        Board.CellSelected += SelectCell;
        ShowScreen();
    }

    // После хода поле могло вырасти, поэтому держим вид на выложенной плитке.
    private void ShowScreen()
    {
        if (screen is null)
            return;

        if (!ReferenceEquals(field, screen.Field))
        {
            if (field is not null)
                field.Redraw -= ShowField;

            field = screen.Field;
            field.Redraw += ShowField;
        }

        ShowField();

        if (field.PlacedCell is BoardPosition placed)
            Board.CenterOn(placed);
    }

    // Поворот или выбор клетки: перерисовываем поле под текущий поворот.
    private void ShowField()
    {
        if (field is null)
            return;

        ShowTileOfTheTurn();
        Board.ShowTiles(field.Tiles);
        Board.ShowPlacements(field.RotatedTile, field.Cells);
        ShowSelection();
    }

    private void ShowTileOfTheTurn() =>
        TileHost.Content = field?.RotatedTile is { } tile ? new TileArtwork(tile) : null;

    private void ShowSelection()
    {
        if (field?.Selected is TilePlacement placement && field.RotatedTile is { } tile)
            Board.ShowPendingPlacement(placement.Position, tile);
        else
            Board.ClearPendingPlacement();
    }

    private void SelectCell(BoardPosition cell) => field?.Select(cell);
}