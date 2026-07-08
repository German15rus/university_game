using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Синглтон, живущий между сценами.
/// Хранит жизни, счёт пятёрок, чекпоинт, номер текущего уровня.
/// Управляет загрузкой сцен, Game Over и победой над боссом.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Настройки")]
    public int maxLives = 3;          // максимум жизней
    public int fivesPerLife = 10;     // сколько пятёрок нужно для доп. жизни

    // Названия курсов по номеру уровня (индекс 0 = Level1)
    public static readonly string[] CourseNames =
    {
        "Математический анализ",
        "Линейная алгебра",
        "Дифференциальные уравнения",
        "Теория вероятностей"
    };

    public const int TotalLevels = 4;

    // Ключ PlayerPrefs для сохранения прогресса (в WebGL хранится в IndexedDB браузера)
    private const string ProgressKey = "UnlockedLevel";

    /// <summary>Максимальный открытый уровень (сохраняется между запусками игры).</summary>
    public static int SavedLevel => PlayerPrefs.GetInt(ProgressKey, 1);

    // --- Текущее состояние ---
    public int Lives { get; private set; }
    public int Fives { get; private set; }            // всего собрано пятёрок (счёт)
    public int CurrentLevel { get; private set; } = 1; // номер уровня 1..4

    private int fivesTowardsLife;      // счётчик пятёрок до дополнительной жизни
    private Vector3 checkpointPosition;
    private bool hasCheckpoint;

    // События для UI (UIController подписывается и обновляет текст/сердечки)
    public event Action OnStatsChanged;

    private void Awake()
    {
        // Классический паттерн синглтона: одна копия на всю игру
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>При загрузке любой сцены сбрасываем паузу и, если это уровень, — состояние уровня.</summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f; // на случай, если сцену покинули из меню паузы

        if (scene.name.StartsWith("Level"))
        {
            // Вытаскиваем номер уровня из имени сцены: "Level3" -> 3
            if (int.TryParse(scene.name.Substring(5), out int lvl))
                CurrentLevel = lvl;

            // Перезапуск уровня: жизни и чекпоинт сбрасываются
            Lives = maxLives;
            hasCheckpoint = false;

            // Стартовый чекпоинт = позиция игрока в начале уровня
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                checkpointPosition = player.transform.position;

            OnStatsChanged?.Invoke();
        }
    }

    // ================== ПЯТЁРКИ ==================

    /// <summary>Игрок подобрал «пятёрку».</summary>
    public void AddFive()
    {
        Fives++;
        fivesTowardsLife++;

        // Каждые N пятёрок — дополнительная жизнь (не выше максимума)
        if (fivesTowardsLife >= fivesPerLife)
        {
            fivesTowardsLife = 0;
            if (Lives < maxLives)
                Lives++;
        }
        OnStatsChanged?.Invoke();
    }

    // ================== ЖИЗНИ / УРОН ==================

    /// <summary>
    /// Игрок получил урон (враг, снаряд, препятствие).
    /// Возвращает true, если игрок ещё жив (продолжает с места),
    /// false — если жизни кончились (ушли в Game Over).
    /// </summary>
    public bool PlayerHit()
    {
        Lives--;
        OnStatsChanged?.Invoke();

        if (Lives <= 0)
        {
            GameOver();
            return false;
        }
        return true;
    }

    /// <summary>
    /// Игрок упал в пропасть: теряет жизнь и возрождается на чекпоинте.
    /// </summary>
    public void PlayerFell(PlayerController player)
    {
        Lives--;
        OnStatsChanged?.Invoke();

        if (Lives <= 0)
        {
            GameOver();
        }
        else
        {
            player.Respawn(checkpointPosition);
        }
    }

    // ================== ЧЕКПОИНТЫ ==================

    public void SetCheckpoint(Vector3 position)
    {
        checkpointPosition = position;
        hasCheckpoint = true;
    }

    public Vector3 GetCheckpoint() => checkpointPosition;

    // ================== СЦЕНЫ ==================

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    /// <summary>Вызывается боссом при его смерти.</summary>
    public void BossDefeated()
    {
        // Сохраняем прогресс: открываем следующий уровень
        int unlocked = Mathf.Min(CurrentLevel + 1, TotalLevels);
        if (unlocked > SavedLevel)
        {
            PlayerPrefs.SetInt(ProgressKey, unlocked);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene("Victory");
    }

    /// <summary>Из сцены Victory: следующий уровень или финальный диплом.</summary>
    public void LoadNextLevel()
    {
        if (CurrentLevel >= TotalLevels)
            SceneManager.LoadScene("FinalDiploma");
        else
            SceneManager.LoadScene("Level" + (CurrentLevel + 1));
    }

    public void RetryLevel()
    {
        SceneManager.LoadScene("Level" + CurrentLevel);
    }

    public void LoadMainMenu()
    {
        // Полный сброс прогресса при выходе в меню
        Fives = 0;
        fivesTowardsLife = 0;
        CurrentLevel = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void StartNewGame()
    {
        Fives = 0;
        fivesTowardsLife = 0;
        CurrentLevel = 1;
        SceneManager.LoadScene("Level1");
    }

    /// <summary>Кнопка «Продолжить» в главном меню: старт с последнего открытого уровня.</summary>
    public void ContinueGame()
    {
        Fives = 0;
        fivesTowardsLife = 0;
        SceneManager.LoadScene("Level" + SavedLevel);
    }
}
