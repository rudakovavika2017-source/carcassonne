namespace Carcassonne.Desktop.Navigation;

/// <summary>Переключение экранов приложения.</summary>
public interface INavigator
{
    /// <summary>Показывает главное меню.</summary>
    void ShowMainMenu();

    /// <summary>Показывает экран настройки партии.</summary>
    void ShowPlayerSetup();

    /// <summary>Показывает правила игры.</summary>
    void ShowRules();
}