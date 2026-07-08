using System.Collections;
using UnityEngine;

/// <summary>
/// Управление игроком: бег, прыжок, урон, неуязвимость, возрождение.
/// Ввод приходит из двух источников:
///  - клавиатура (стрелки + пробел) — для теста в редакторе;
///  - экранные кнопки (UIController вызывает SetMoveInput / PressJump).
/// Требует: Rigidbody2D (Dynamic, Freeze Rotation Z), BoxCollider2D, tag "Player".
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 6f;       // скорость бега
    public float jumpForce = 13f;      // сила прыжка

    [Header("Проверка земли")]
    public LayerMask groundLayer;      // слой Ground (платформы, препятствия)
    public float groundCheckDistance = 0.1f;

    [Header("Урон")]
    public float invincibleDuration = 1.5f;  // длительность неуязвимости
    public float knockbackForce = 7f;        // сила отбрасывания
    public float blinkInterval = 0.1f;       // частота мигания

    [Header("Отскок от врага")]
    public float stompBounce = 8f;     // подпрыгивание после уничтожения врага

    // --- приватные поля ---
    private Rigidbody2D rb;
    private BoxCollider2D box;
    private SpriteRenderer sprite;

    private float keyboardInput;   // -1..1 с клавиатуры
    private float buttonInput;     // -1..1 с экранных кнопок
    private bool jumpRequested;    // запрошен прыжок (кнопка или пробел)
    private bool controlLocked;    // блокировка управления (во время отбрасывания)

    public bool IsInvincible { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true; // не даём прямоугольнику заваливаться
    }

    private void Update()
    {
        // Клавиатура (для теста в редакторе)
        keyboardInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space))
            PressJump();
    }

    private void FixedUpdate()
    {
        if (controlLocked) return; // во время отбрасывания игрок не управляется

        // Экранные кнопки имеют приоритет, иначе клавиатура
        float input = Mathf.Abs(buttonInput) > 0.01f ? buttonInput : keyboardInput;

        // Горизонтальная скорость задаётся напрямую (аркадное управление, как в Марио)
        rb.velocity = new Vector2(input * moveSpeed, rb.velocity.y);

        // Прыжок — только с земли
        if (jumpRequested)
        {
            jumpRequested = false;
            if (IsGrounded())
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    // ================== ВВОД ОТ UI ==================

    /// <summary>Вызывается экранными кнопками: -1 (влево), 0 (отпущено), 1 (вправо).</summary>
    public void SetMoveInput(float value) => buttonInput = value;

    /// <summary>Вызывается кнопкой прыжка и пробелом.</summary>
    public void PressJump() => jumpRequested = true;

    // ================== ЗЕМЛЯ ==================

    /// <summary>
    /// Проверка земли: узкий прямоугольник чуть ниже коллайдера.
    /// Надёжнее одиночного Raycast — срабатывает и на краю платформы.
    /// </summary>
    public bool IsGrounded()
    {
        Bounds b = box.bounds;
        Vector2 boxCenter = new Vector2(b.center.x, b.min.y - groundCheckDistance / 2f);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, groundCheckDistance);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer) != null;
    }

    // ================== УРОН И СМЕРТЬ ==================

    /// <summary>
    /// Получение урона. sourcePosition — откуда прилетел урон (для направления отбрасывания).
    /// </summary>
    public void TakeDamage(Vector2 sourcePosition)
    {
        if (IsInvincible) return;

        bool alive = GameManager.Instance.PlayerHit();
        if (!alive) return; // GameManager уже загрузил сцену GameOver

        // Отбрасывание в сторону от источника урона
        float dir = transform.position.x < sourcePosition.x ? -1f : 1f;
        rb.velocity = Vector2.zero;
        rb.AddForce(new Vector2(dir * knockbackForce, knockbackForce * 0.75f), ForceMode2D.Impulse);

        StartCoroutine(KnockbackLock());
        StartCoroutine(InvincibilityBlink());
    }

    /// <summary>Игрок упал в пропасть (вызывает DeathZone).</summary>
    public void FallIntoPit()
    {
        GameManager.Instance.PlayerFell(this);
    }

    /// <summary>Возрождение на чекпоинте.</summary>
    public void Respawn(Vector3 position)
    {
        rb.velocity = Vector2.zero;
        transform.position = position;
        StartCoroutine(InvincibilityBlink()); // короткая защита после возрождения
    }

    /// <summary>Подпрыгивание после того, как раздавили врага или ударили босса.</summary>
    public void BounceUp()
    {
        rb.velocity = new Vector2(rb.velocity.x, stompBounce);
    }

    // Короткая блокировка управления, чтобы отбрасывание ощущалось
    private IEnumerator KnockbackLock()
    {
        controlLocked = true;
        yield return new WaitForSeconds(0.25f);
        controlLocked = false;
    }

    // Мигание спрайта на время неуязвимости
    private IEnumerator InvincibilityBlink()
    {
        IsInvincible = true;
        float elapsed = 0f;
        while (elapsed < invincibleDuration)
        {
            sprite.enabled = !sprite.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }
        sprite.enabled = true;
        IsInvincible = false;
    }
}
