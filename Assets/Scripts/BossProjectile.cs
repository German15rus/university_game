using UnityEngine;

/// <summary>
/// Снаряд босса («формула» или «неуд»).
/// Летит по прямой в заданном направлении, наносит игроку урон при касании,
/// уничтожается при попадании в игрока, землю или по истечении времени жизни.
/// Требует: Collider2D с галочкой Is Trigger, Rigidbody2D (Kinematic).
/// </summary>
public class BossProjectile : MonoBehaviour
{
    public float lifetime = 5f;   // самоуничтожение через N секунд

    private Vector2 velocity;

    /// <summary>Запуск снаряда: направление и скорость задаёт босс.</summary>
    public void Launch(Vector2 direction, float speed)
    {
        velocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        // Простое движение по прямой без физики
        transform.position += (Vector3)(velocity * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Не реагируем на босса, других врагов и собираемые предметы
        if (other.CompareTag("Enemy")) return;
        if (other.GetComponent<Collectable>() != null) return;
        if (other.GetComponent<BossProjectile>() != null) return;

        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
                player.TakeDamage(transform.position);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            // Столкнулись с землёй/платформой/препятствием
            Destroy(gameObject);
        }
    }
}
