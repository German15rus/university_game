using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI игрового уровня: счётчик пятёрок, сердечки, пауза, экранные кнопки управления.
/// Вешается на Canvas. Все ссылки назначаются в инспекторе.
/// ВАЖНО: используем «старый» UnityEngine.UI.Text, потому что стандартный шрифт
/// TextMeshPro (LiberationSans) не содержит кириллицу.
/// </summary>
public class UIController : MonoBehaviour
{
    [Header("Ссылки на игрока")]
    public PlayerController player;

    [Header("Индикаторы")]
    public Text fivesText;             // текст «Оценки: N»
    public GameObject[] heartIcons;    // 3 квадрата-сердечка

    [Header("Панели")]
    public GameObject pausePanel;      // меню паузы (по умолчанию выключено)
    public GameObject controlsPanel;   // панель с кнопками ← → и прыжком

    // Состояние экранных кнопок движения
    private bool leftHeld;
    private bool rightHeld;

    private void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.GetComponent<PlayerController>();
        }

        // Подписываемся на изменения жизней/очков
        GameManager.Instance.OnStatsChanged += RefreshHud;
        RefreshHud();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= RefreshHud;
    }

    /// <summary>Обновление счётчика пятёрок и сердечек.</summary>
    private void RefreshHud()
    {
        if (fivesText != null)
            fivesText.text = "Оценки: " + GameManager.Instance.Fives;

        for (int i = 0; i < heartIcons.Length; i++)
            heartIcons[i].SetActive(i < GameManager.Instance.Lives);
    }

    // ================== ЭКРАННЫЕ КНОПКИ ДВИЖЕНИЯ ==================
    // Эти методы назначаются в инспекторе на события HoldButton
    // (onPressed / onReleased) у кнопок «влево», «вправо», «прыжок».

    public void LeftPressed()   { leftHeld = true;  UpdateMove(); }
    public void LeftReleased()  { leftHeld = false; UpdateMove(); }
    public void RightPressed()  { rightHeld = true; UpdateMove(); }
    public void RightReleased() { rightHeld = false; UpdateMove(); }

    public void JumpPressed()
    {
        if (player != null)
            player.PressJump();
    }

    /// <summary>Сводим состояние двух кнопок в одно значение -1/0/1.</summary>
    private void UpdateMove()
    {
        if (player == null) return;
        float dir = 0f;
        if (leftHeld)  dir -= 1f;
        if (rightHeld) dir += 1f;
        player.SetMoveInput(dir);
    }

    // ================== ПАУЗА ==================

    /// <summary>Кнопка паузы в углу экрана.</summary>
    public void Pause()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        controlsPanel.SetActive(false); // отключаем кнопки управления при паузе
    }

    /// <summary>Кнопка «Продолжить» в меню паузы.</summary>
    public void Resume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    /// <summary>Кнопка «Заново» в меню паузы.</summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        GameManager.Instance.RetryLevel();
    }

    /// <summary>Кнопка «В меню» в меню паузы.</summary>
    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadMainMenu();
    }
}
