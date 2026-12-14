namespace Carcassonne.Desktop.ViewModels;

/// <summary>Строка таблицы счёта на панели хода.</summary>
/// <param name="Number">Номер по порядку хода.</param>
/// <param name="Name">Имя игрока.</param>
/// <param name="Color">Цвет и рисунок фигурки.</param>
/// <param name="Score">Победные очки.</param>
/// <param name="MeeplesLeft">Сколько фигурок осталось в запасе.</param>
/// <param name="IsActive">Сейчас ходит этот игрок.</param>
public sealed record PlayerScoreRow(
    int Number,
    string Name,
    PlayerColorOption Color,
    int Score,
    int MeeplesLeft,
    bool IsActive);