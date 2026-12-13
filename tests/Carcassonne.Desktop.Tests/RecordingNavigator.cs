using Carcassonne.Desktop.Navigation;

namespace Carcassonne.Desktop.Tests;

/// <summary>Навигатор, запоминающий запрошенные экраны.</summary>
internal sealed class RecordingNavigator : INavigator
{
    /// <summary>Запрошенные экраны в порядке запросов.</summary>
    public List<string> Calls { get; } = [];

    /// <inheritdoc />
    public void ShowMainMenu() => Calls.Add(nameof(ShowMainMenu));

    /// <inheritdoc />
    public void ShowPlayerSetup() => Calls.Add(nameof(ShowPlayerSetup));

    /// <inheritdoc />
    public void ShowRules() => Calls.Add(nameof(ShowRules));
}