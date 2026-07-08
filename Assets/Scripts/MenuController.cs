using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Контроллер для сцен-меню: MainMenu, GameOver, Victory, FinalDiploma.
/// Один скрипт на все меню — просто назначайте нужные методы на кнопки.
/// На сцене Victory поле victoryText заполняется автоматически
/// («[Название курса] сдан!»).
/// ВАЖНО: если GameManager отсутствует на сцене (запуск меню напрямую
/// в редакторе), создаём его из префаба — поле gameManagerPrefab.
/// </summary>
public class MenuController : MonoBehaviour
{
    [Header("Префаб GameManager (на случай запуска сцены напрямую)")]
    public GameObject gameManagerPrefab;

    [Header("Только для сцены Victory")]
    public Text victoryText; // сюда пишется «[Курс] сдан!»

    [Header("Только для сцены MainMenu")]
    public GameObject continueButton; // кнопка «Продолжить» — прячется, если прогресса нет

    private void Start()
    {
        // Страховка: если сцену запустили напрямую без GameManager
        if (GameManager.Instance == null && gameManagerPrefab != null)
            Instantiate(gameManagerPrefab);

        // Кнопка «Продолжить» видна только при сохранённом прогрессе (уровень 2+)
        if (continueButton != null)
            continueButton.SetActive(GameManager.SavedLevel > 1);

        // Заполняем текст победы названием пройденного курса
        if (victoryText != null && GameManager.Instance != null)
        {
            int idx = Mathf.Clamp(GameManager.Instance.CurrentLevel - 1, 0,
                                  GameManager.CourseNames.Length - 1);
            victoryText.text = "«" + GameManager.CourseNames[idx] + "» сдан!";
        }
    }

    // ===== Методы для кнопок (назначаются в инспекторе OnClick) =====

    /// <summary>MainMenu → «Играть»; FinalDiploma → «Играть снова» ведёт в меню.</summary>
    public void Play()
    {
        GameManager.Instance.StartNewGame();
    }

    /// <summary>MainMenu → «Продолжить» (старт с последнего открытого уровня).</summary>
    public void Continue()
    {
        GameManager.Instance.ContinueGame();
    }

    /// <summary>GameOver → «Повторить уровень».</summary>
    public void RetryLevel()
    {
        GameManager.Instance.RetryLevel();
    }

    /// <summary>GameOver / FinalDiploma → «В главное меню» / «Играть снова».</summary>
    public void ToMainMenu()
    {
        GameManager.Instance.LoadMainMenu();
    }

    /// <summary>Victory → «Далее» (следующий уровень или FinalDiploma).</summary>
    public void NextLevel()
    {
        GameManager.Instance.LoadNextLevel();
    }
}
