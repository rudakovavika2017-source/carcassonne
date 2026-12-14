using Carcassonne.Core.Game;
using Carcassonne.Desktop.ViewModels;
using Xunit;

namespace Carcassonne.Desktop.Tests;

public class GameScreenViewModelTests
{
    [Fact]
    public void GameScreenBuildsTheTurnPanel()
    {
        GameRosterEntry[] players = [Entry(1, "Аня", "red"), Entry(2, "Боря", "blue")];

        var screen = new GameScreenViewModel(players, DemoPosition.CreateSession(["Аня", "Боря"]), () => { });

        Assert.Equal("Партия", screen.Title);
        Assert.Equal(new[] { "Аня", "Боря" }, screen.Panel.Rows.Select(row => row.Name));
        Assert.Equal("Аня", screen.Panel.ActivePlayer.Name);
        Assert.Equal(1, screen.Panel.PhaseNumber);
    }

    [Fact]
    public void ShellOpensTheGameScreenWithTheGivenRoster()
    {
        var shell = new MainWindowViewModel(() => { });
        GameRosterEntry[] roster = [Entry(1, "Аня", "red"), Entry(2, "Боря", "blue")];

        shell.ShowGame(roster);

        var screen = Assert.IsType<GameScreenViewModel>(shell.CurrentScreen);
        Assert.Equal(new[] { "Аня", "Боря" }, screen.Panel.Rows.Select(row => row.Name));
        Assert.Equal(new[] { "red", "blue" }, screen.Panel.Rows.Select(row => row.Color.Key));
        Assert.All(screen.Panel.Rows, row => Assert.Equal(GameSetup.DemoMeepleSupply, row.MeeplesLeft));
    }

    [Fact]
    public void GameScreenBackReturnsToTheMenu()
    {
        var shell = new MainWindowViewModel(() => { });
        shell.ShowGame([Entry(1, "Аня", "red"), Entry(2, "Боря", "blue")]);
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
        Assert.Equal(new[] { "Игрок 1", "Игрок 2" }, screen.Panel.Rows.Select(row => row.Name));
        Assert.Equal(new[] { "red", "blue" }, screen.Panel.Rows.Select(row => row.Color.Key));
        Assert.NotNull(screen.Field.Tile);
    }

    private static GameRosterEntry Entry(int number, string name, string colorKey) =>
        new(number, name, PlayerPalette.ByKey(colorKey));
}