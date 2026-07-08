using UnityEngine;

/// <summary>
/// Зона смерти под уровнем (широкий невидимый триггер под всеми пропастями).
/// Игрок, упавший сюда, теряет жизнь и возрождается на чекпоинте.
/// Враги и снаряды просто уничтожаются.
/// Требует: BoxCollider2D с галочкой Is Trigger, растянутый под всем уровнем.
/// </summary>
public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
                player.FallIntoPit();
        }
        else
        {
            // Упавшие враги и улетевшие снаряды чистим, чтобы не копились
            Destroy(other.gameObject);
        }
    }
}
