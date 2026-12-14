namespace Carcassonne.Desktop.ViewModels;

/// <summary>Точка в указателе шагов хода.</summary>
/// <param name="Number">Номер шага: 1, 2 или 3.</param>
/// <param name="IsReached">Шаг уже начался.</param>
/// <param name="IsCurrent">Шаг идёт прямо сейчас.</param>
public sealed record PhaseStep(int Number, bool IsReached, bool IsCurrent);
