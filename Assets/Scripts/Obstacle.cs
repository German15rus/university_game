using UnityEngine;

/// <summary>
/// Статичное препятствие (парта, скамейка, стопка книг).
/// Сверху на него можно вставать и перепрыгивать.
/// При столкновении сбоку — наносит урон и отбрасывает игрока
/// (отбрасывание уже встроено в PlayerController.TakeDamage).
/// Требует: BoxCollider2D (не триггер). Rigidbody2D не нужен.
/// Объект должен лежать на слое Ground, чтобы игрок мог на него запрыгивать.
/// </summary>
public class Obstacle : MonoBehaviour
{
    [Tooltip("Если выключено — препятствие просто твёрдый блок без урона")]
    public bool dealsDamage = true;

    [Tooltip("Допуск: насколько нога игрока должна быть выше верха препятствия, чтобы контакт считался безопасным")]
    public float topTolerance = 0.1f;

    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!dealsDamage) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Если ноги игрока выше верхней грани препятствия — он приземлился сверху, урона нет
        float playerBottom = collision.collider.bounds.min.y;
        float obstacleTop = col.bounds.max.y;

        if (playerBottom >= obstacleTop - topTolerance)
            return; // безопасное приземление сверху

        // Боковое столкновение: урон + отбрасывание назад
        player.TakeDamage(transform.position);
    }
}
