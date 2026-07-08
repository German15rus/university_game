using System.Collections;
using UnityEngine;

/// <summary>
/// Собираемый предмет:
///  - Five («пятёрка») — увеличивает счёт, каждые 10 дают жизнь (логика в GameManager);
///  - Answer («правильный ответ») — появляется на арене босса, 3 штуки принудительно
///    переводят босса в уязвимое состояние.
/// Требует: Collider2D с галочкой Is Trigger.
/// Вместо звука при подборе — визуальная «вспышка» (быстро растёт и растворяется).
/// </summary>
public class Collectable : MonoBehaviour
{
    public enum Type { Five, Answer }

    public Type type = Type.Five;

    [Header("Покачивание (чтобы предмет был заметнее)")]
    public float bobAmplitude = 0.15f;
    public float bobSpeed = 2.5f;

    [Header("Вспышка при подборе")]
    public float flashDuration = 0.2f;
    public float flashScale = 2f;

    private Vector3 startPos;
    private bool collected;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (collected) return;
        // Лёгкое покачивание вверх-вниз по синусоиде
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        if (type == Type.Five)
        {
            GameManager.Instance.AddFive();
        }
        else // Answer — сообщаем боссу на сцене
        {
            BossController boss = FindObjectOfType<BossController>();
            if (boss != null)
                boss.AnswerCollected();
        }

        StartCoroutine(FlashAndDestroy());
    }

    /// <summary>Визуальная вспышка вместо звука: масштаб растёт, прозрачность падает.</summary>
    private IEnumerator FlashAndDestroy()
    {
        GetComponent<Collider2D>().enabled = false;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 baseScale = transform.localScale;
        float t = 0f;

        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float k = t / flashDuration;
            transform.localScale = baseScale * Mathf.Lerp(1f, flashScale, k);
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f - k;
                sr.color = c;
            }
            yield return null;
        }
        Destroy(gameObject);
    }
}
