using System.Collections;
using UnityEngine;

/// <summary>
/// Босс-преподаватель в конце уровня.
/// Цикл поведения:
///  1. Атака: серия снарядов-«формул» в сторону игрока с задержками.
///  2. Усталость: босс меняет цвет и замирает — в это время уязвим к прыжку сверху.
///  3. Повтор. Нужно 3 удара по голове для победы.
/// Дополнительно: на арене периодически появляются «правильные ответы» —
/// 3 собранных ответа немедленно переводят босса в усталость (даже посреди атаки).
/// Требует: Rigidbody2D (Kinematic), BoxCollider2D, tag "Enemy".
/// </summary>
public class BossController : MonoBehaviour
{
    [Header("Здоровье")]
    public int maxHealth = 3;

    [Header("Атака")]
    public GameObject projectilePrefab;      // префаб снаряда BossProjectile
    public Transform firePoint;              // точка вылета снаряда (пустой дочерний объект)
    public int shotsPerSeries = 4;           // снарядов в одной серии атак
    public float delayBetweenShots = 1.2f;   // пауза между снарядами
    public float projectileSpeed = 6f;

    [Header("Усталость (уязвимость)")]
    public float tiredDuration = 4f;         // сколько секунд босс уязвим
    public Color tiredColor = new Color(0.5f, 0.5f, 1f); // цвет усталости (синеватый)
    public Color hitFlashColor = Color.white;

    [Header("Правильные ответы")]
    public GameObject answerPrefab;          // префаб Collectable типа Answer
    public Transform[] answerSpawnPoints;    // точки появления ответов на арене
    public float answerSpawnInterval = 6f;   // как часто появляется новый ответ
    public int answersToStun = 3;            // сколько ответов нужно собрать

    [Header("Патрулирование (небольшое движение по арене)")]
    public float patrolHalfWidth = 2f;       // насколько босс ходит влево-вправо
    public float patrolSpeed = 1.5f;

    [Header("Прочее")]
    public float stompThreshold = 0.3f;      // порог определения прыжка сверху

    // --- состояние ---
    private enum State { Attacking, Tired }
    private State state = State.Attacking;

    private int health;
    private int answersCollected;
    private Vector3 startPos;
    private float patrolDir = 1f;
    private SpriteRenderer sprite;
    private Color normalColor;
    private Transform playerTransform;
    private Coroutine behaviourRoutine;

    private void Start()
    {
        health = maxHealth;
        startPos = transform.position;
        sprite = GetComponent<SpriteRenderer>();
        normalColor = sprite.color;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;

        behaviourRoutine = StartCoroutine(BehaviourLoop());
        StartCoroutine(AnswerSpawner());
    }

    private void Update()
    {
        // Лёгкое патрулирование только во время атаки; уставший босс замирает
        if (state == State.Attacking)
        {
            transform.position += Vector3.right * patrolDir * patrolSpeed * Time.deltaTime;
            if (Mathf.Abs(transform.position.x - startPos.x) > patrolHalfWidth)
                patrolDir = -patrolDir;
        }
    }

    // ================== ОСНОВНОЙ ЦИКЛ ==================

    private IEnumerator BehaviourLoop()
    {
        while (true)
        {
            // --- Фаза атаки: серия снарядов ---
            state = State.Attacking;
            sprite.color = normalColor;

            for (int i = 0; i < shotsPerSeries; i++)
            {
                yield return new WaitForSeconds(delayBetweenShots);
                Fire();
            }

            // --- Фаза усталости: босс уязвим ---
            yield return StartCoroutine(TiredPhase());
        }
    }

    private IEnumerator TiredPhase()
    {
        state = State.Tired;
        sprite.color = tiredColor;
        yield return new WaitForSeconds(tiredDuration);
        state = State.Attacking;
        sprite.color = normalColor;
    }

    /// <summary>Выстрел снарядом в сторону игрока.</summary>
    private void Fire()
    {
        if (projectilePrefab == null || playerTransform == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        // Снаряд летит по прямой в сторону, где сейчас игрок
        Vector2 dir = (playerTransform.position - spawnPos).normalized;
        proj.GetComponent<BossProjectile>().Launch(dir, projectileSpeed);
    }

    // ================== ПРАВИЛЬНЫЕ ОТВЕТЫ ==================

    /// <summary>Периодически спавним «правильный ответ» в случайной точке арены.</summary>
    private IEnumerator AnswerSpawner()
    {
        while (true)
        {
            yield return new WaitForSeconds(answerSpawnInterval);
            if (answerPrefab == null || answerSpawnPoints.Length == 0) continue;

            // Не спавним больше одного ответа одновременно, чтобы не захламлять арену
            if (FindObjectOfType<Collectable>() != null &&
                System.Array.Exists(FindObjectsOfType<Collectable>(),
                    c => c.type == Collectable.Type.Answer))
                continue;

            Transform point = answerSpawnPoints[Random.Range(0, answerSpawnPoints.Length)];
            Instantiate(answerPrefab, point.position, Quaternion.identity);
        }
    }

    /// <summary>Вызывается Collectable, когда игрок подобрал «правильный ответ».</summary>
    public void AnswerCollected()
    {
        answersCollected++;
        if (answersCollected >= answersToStun)
        {
            answersCollected = 0;
            ForceTired();
        }
    }

    /// <summary>Принудительная усталость — прерываем текущий цикл и уходим в уязвимость.</summary>
    private void ForceTired()
    {
        if (state == State.Tired) return; // уже уязвим

        if (behaviourRoutine != null)
            StopCoroutine(behaviourRoutine);
        behaviourRoutine = StartCoroutine(ForcedTiredThenLoop());
    }

    private IEnumerator ForcedTiredThenLoop()
    {
        yield return StartCoroutine(TiredPhase());
        behaviourRoutine = StartCoroutine(BehaviourLoop());
    }

    // ================== ПОЛУЧЕНИЕ УРОНА ==================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Прыжок на голову: ноги игрока выше верхней трети босса
        float playerBottom = collision.collider.bounds.min.y;
        bool stomp = playerBottom > transform.position.y + stompThreshold;

        if (stomp && state == State.Tired)
        {
            player.BounceUp();
            TakeHit();
        }
        else
        {
            // Босс не уязвим или касание сбоку — урон игроку
            player.TakeDamage(transform.position);
        }
    }

    private void TakeHit()
    {
        health--;
        StartCoroutine(HitFlash());

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // После удара босс сразу «просыпается» и снова атакует
            if (behaviourRoutine != null)
                StopCoroutine(behaviourRoutine);
            behaviourRoutine = StartCoroutine(BehaviourLoop());
        }
    }

    private IEnumerator HitFlash()
    {
        sprite.color = hitFlashColor;
        yield return new WaitForSeconds(0.15f);
        sprite.color = state == State.Tired ? tiredColor : normalColor;
    }

    private void Die()
    {
        StopAllCoroutines();
        // Убираем все оставшиеся снаряды с арены
        foreach (BossProjectile p in FindObjectsOfType<BossProjectile>())
            Destroy(p.gameObject);

        // Победа: GameManager загрузит сцену Victory
        GameManager.Instance.BossDefeated();
    }
}
