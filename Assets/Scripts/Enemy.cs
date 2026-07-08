using System.Collections;
using UnityEngine;

/// <summary>
/// Враг («Двойка», «Формула», «НК»).
/// Патрулирует между двумя точками (по земле или в воздухе).
/// Уничтожается прыжком сверху; при касании сбоку/снизу наносит игроку урон.
/// Требует: Rigidbody2D (для летающих — Kinematic, для наземных — Dynamic),
/// BoxCollider2D или CircleCollider2D, tag "Enemy".
/// </summary>
public class Enemy : MonoBehaviour
{
    public enum MoveType
    {
        WalkPatrol,   // ходит по земле между точками
        FlyPatrol,    // летает между точками (гравитация не действует)
        Static        // стоит на месте
    }

    [Header("Движение")]
    public MoveType moveType = MoveType.WalkPatrol;
    public float moveSpeed = 2f;
    [Tooltip("Смещение точек патруля относительно стартовой позиции")]
    public Vector2 patrolOffsetA = new Vector2(-2f, 0f);
    public Vector2 patrolOffsetB = new Vector2(2f, 0f);

    [Header("Уничтожение")]
    [Tooltip("Насколько нога игрока должна быть выше центра врага, чтобы засчитать прыжок сверху")]
    public float stompThreshold = 0.15f;

    private Vector2 pointA;      // мировые точки патруля
    private Vector2 pointB;
    private Vector2 target;
    private Rigidbody2D rb;
    private bool dead;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Переводим смещения в мировые координаты один раз на старте
        pointA = (Vector2)transform.position + patrolOffsetA;
        pointB = (Vector2)transform.position + patrolOffsetB;
        target = pointB;

        // Летающие враги не должны падать
        if (moveType == MoveType.FlyPatrol && rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void FixedUpdate()
    {
        if (dead || moveType == MoveType.Static) return;

        // Движемся к текущей цели
        Vector2 pos = transform.position;
        Vector2 newPos = Vector2.MoveTowards(pos, target, moveSpeed * Time.fixedDeltaTime);

        if (moveType == MoveType.WalkPatrol)
        {
            // Наземный враг: двигаем только по X, Y оставляем физике (гравитации)
            if (rb != null)
                rb.velocity = new Vector2(Mathf.Sign(target.x - pos.x) * moveSpeed, rb.velocity.y);
        }
        else if (rb != null)
        {
            rb.MovePosition(newPos); // летающий: двигаем кинематически по обеим осям
        }

        // Достигли точки — разворачиваемся
        float distance = moveType == MoveType.WalkPatrol
            ? Mathf.Abs(target.x - pos.x)
            : Vector2.Distance(pos, target);

        if (distance < 0.1f)
            target = (target == pointA) ? pointB : pointA;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (dead) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Нижняя граница коллайдера игрока
        float playerBottom = collision.collider.bounds.min.y;

        // Прыжок сверху: ноги игрока выше центра врага И игрок движется вниз (или стоит на нём)
        bool stomp = playerBottom > transform.position.y + stompThreshold
                     && collision.relativeVelocity.y <= 0.5f;

        if (stomp)
        {
            player.BounceUp();  // отскок игрока, как в Марио
            Die();
        }
        else
        {
            player.TakeDamage(transform.position);
        }
    }

    /// <summary>Смерть врага: сплющивается и исчезает (визуальная «вспышка» вместо анимации).</summary>
    private void Die()
    {
        dead = true;

        // Отключаем физику, чтобы труп не мешал игроку
        foreach (Collider2D col in GetComponents<Collider2D>())
            col.enabled = false;
        if (rb != null)
            rb.simulated = false;

        StartCoroutine(SquashAndDestroy());
    }

    private IEnumerator SquashAndDestroy()
    {
        // Сплющиваем по вертикали — простая замена анимации смерти
        transform.localScale = new Vector3(transform.localScale.x * 1.3f,
                                           transform.localScale.y * 0.3f, 1f);
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }

    // Рисуем маршрут патруля в редакторе для удобной расстановки
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 a = Application.isPlaying ? pointA : (Vector2)transform.position + patrolOffsetA;
        Vector2 b = Application.isPlaying ? pointB : (Vector2)transform.position + patrolOffsetB;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireSphere(a, 0.15f);
        Gizmos.DrawWireSphere(b, 0.15f);
    }
}
