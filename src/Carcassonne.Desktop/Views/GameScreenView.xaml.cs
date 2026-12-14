using System.Windows.Controls;
using Carcassonne.Desktop.ViewModels;

namespace Carcassonne.Desktop.Views;

public partial class GameScreenView : UserControl
{
    public GameScreenView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => ShowTileOfTheTurn();
    }

    // Плитку хода рисует готовое изображение плитки из компонента поля.
    private void ShowTileOfTheTurn() =>
        TileHost.Content = DataContext is GameScreenViewModel screen && screen.Panel.Tile is { } tile
            ? new TileArtwork(tile)
            : null;
}
