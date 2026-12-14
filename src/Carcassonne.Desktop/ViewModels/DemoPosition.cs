using Carcassonne.Core.Game;
using Carcassonne.Core.Tiles;

namespace Carcassonne.Desktop.ViewModels;

/// <summary>Демонстрационная партия для экрана игры.</summary>
public static class DemoPosition
{
    /// <summary>Создаёт снимок начала демо-партии с заданными игроками.</summary>
    public static GameSnapshot Create(IEnumerable<string> playerIds) =>
        GameState.Start(GameSetup.CreateDemo(playerIds, DemoDeck())).CaptureSnapshot();

    /// <summary>Колода демо-партии из образцов плиток.</summary>
    public static IReadOnlyList<TileDefinition> DemoDeck()
    {
        TileDefinition[] kinds =
        [
            SampleTiles.StraightRoad,
            SampleTiles.CurvedRoad,
            SampleTiles.RoadEnd,
            SampleTiles.Crossroads,
            SampleTiles.CityEnd,
            SampleTiles.CityEndWithPennant,
            SampleTiles.CityAcross,
            SampleTiles.SplitCities,
            SampleTiles.RoadEndAtCity,
            SampleTiles.Monastery,
            SampleTiles.MonasteryWithRoad
        ];

        // Демо-партия состоит из 48 плиток: стартовая плитка и 47 плиток колоды.
        int count = GameSetup.DemoTileCount - 1;
        var deck = new List<TileDefinition>(count);
        while (deck.Count < count)
            deck.Add(kinds[deck.Count % kinds.Length]);

        return deck.AsReadOnly();
    }
}