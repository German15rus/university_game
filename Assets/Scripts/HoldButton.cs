using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

/// <summary>
/// Кнопка «зажал — держится, отпустил — отпустилась».
/// Обычный Button срабатывает только по клику, а для бега нужно удержание,
/// поэтому используем интерфейсы PointerDown/PointerUp.
/// Вешается на UI Image (кнопки ←, →, прыжок).
/// События назначаются в инспекторе (например, PlayerController.SetMoveInput).
/// </summary>
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnityEvent onPressed;   // палец коснулся кнопки
    public UnityEvent onReleased;  // палец отпустил кнопку

    /// <summary>Кнопка сейчас зажата (можно опрашивать из кода).</summary>
    public bool IsHeld { get; private set; }

    public void OnPointerDown(PointerEventData eventData)
    {
        IsHeld = true;
        onPressed?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsHeld = false;
        onReleased?.Invoke();
    }

    // Если кнопку отключили (например, при паузе), сбрасываем состояние,
    // иначе игрок «побежит сам» после снятия паузы
    private void OnDisable()
    {
        if (IsHeld)
        {
            IsHeld = false;
            onReleased?.Invoke();
        }
    }
}
