namespace Carcassonne.Desktop.ViewModels;

/// <summary>Игрок в составе партии.</summary>
/// <param name="Number">Номер по порядку хода.</param>
/// <param name="Name">Имя игрока.</param>
/// <param name="Color">Цвет.</param>
public sealed record GameRosterEntry(int Number, string Name, PlayerColorOption Color);