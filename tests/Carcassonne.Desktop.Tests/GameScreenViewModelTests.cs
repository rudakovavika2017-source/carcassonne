using Carcassonne.Core.Game;
using Carcassonne.Desktop.ViewModels;
using Xunit;

namespace Carcassonne.Desktop.Tests;

public class GameScreenViewModelTests
{
    [Fact]
    public void GameScreenShowsTheWholeRoster()
    {
        GameRosterEntry[] players = [Entry(1, "Аня", "red"), Entry(2, "Боря", "blue")];

        var screen = new GameScreenViewModel(players, GameSetup.DemoMeepleSupply, () => { });

        Assert.Equal("Партия", screen.Title);
        Assert.Equal(players, screen.Players);
        Assert.Equal(GameSetup.DemoMeepleSupply, screen.MeepleSupply);
    }

    [Fact]
    public void ShellOpensTheGameScreenWithTheGivenRoster()
    {
        var shell = new MainWindowViewModel(() => { });
        GameRosterEntry[] roster = [Entry(1, "Аня", "red"), Entry(2, "Боря", "blue")];

        shell.ShowGame(roster);

        var screen = Assert.IsType<GameScreenViewModel>(shell.CurrentScreen);
        Assert.Equal(roster, screen.Players);
        Assert.Equal(GameSetup.DemoMeepleSupply, screen.MeepleSupply);
    }

    [Fact]
    public void GameScreenBackReturnsToTheMenu()
    {
        var shell = new MainWindowViewModel(() => { });
        shell.ShowGame([Entry(1, "Аня", "red")]);
        var screen = Assert.IsType<GameScreenViewModel>(shell.CurrentScreen);

        screen.Back.Execute(null);

        Assert.IsType<MainMenuViewModel>(shell.CurrentScreen);
    }

    [Fact]
    public void SetupStartOpensTheGameScreen()
    {
        var shell = new MainWindowViewModel(() => { });
        shell.ShowPlayerSetup();
        var setup = Assert.IsType<PlayerSetupViewModel>(shell.CurrentScreen);

        setup.StartGame.Execute(null);

        var screen = Assert.IsType<GameScreenViewModel>(shell.CurrentScreen);
        Assert.Equal(new[] { "Игрок 1", "Игрок 2" }, screen.Players.Select(player => player.Name));
        Assert.Equal(new[] { "red", "blue" }, screen.Players.Select(player => player.Color.Key));
        Assert.Equal(GameSetup.DemoMeepleSupply, screen.MeepleSupply);
    }

    private static GameRosterEntry Entry(int number, string name, string colorKey) =>
        new(number, name, PlayerPalette.ByKey(colorKey));
}