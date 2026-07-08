using UnityEngine;

/// <summary>
/// Плавное слежение камеры за игроком.
/// Вешается на Main Camera. Ограничивается по границам уровня,
/// чтобы камера не показывала пустоту за краями.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;          // игрок (если пусто — найдём по тегу)
    public float smoothSpeed = 5f;    // скорость сглаживания
    public Vector2 offset = new Vector2(0f, 1f); // смещение (камера чуть выше игрока)

    [Header("Границы уровня (мировые координаты центра камеры)")]
    public float minX = 0f;
    public float maxX = 100f;
    public float minY = 0f;
    public float maxY = 20f;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(
            Mathf.Clamp(target.position.x + offset.x, minX, maxX),
            Mathf.Clamp(target.position.y + offset.y, minY, maxY),
            transform.position.z); // Z камеры не трогаем (-10)

        transform.position = Vector3.Lerp(transform.position, desired,
                                          smoothSpeed * Time.deltaTime);
    }
}
