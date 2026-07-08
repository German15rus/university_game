using UnityEngine;

/// <summary>
/// Чекпоинт (жёлтый квадрат с флажком).
/// При касании игроком запоминает позицию возрождения в GameManager
/// и меняет цвет, показывая, что активирован.
/// Требует: Collider2D с галочкой Is Trigger.
/// </summary>
public class Checkpoint : MonoBehaviour
{
    public Color activatedColor = Color.green;

    private bool activated;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;

        activated = true;
        // Точка возрождения — чуть выше чекпоинта, чтобы игрок не застрял в земле
        GameManager.Instance.SetCheckpoint(transform.position + Vector3.up * 0.5f);

        // Перекрашиваем сам чекпоинт и все дочерние части (флажок)
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
            sr.color = activatedColor;
    }
}
