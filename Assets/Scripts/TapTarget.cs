using UnityEngine;
using UnityEngine.EventSystems;

public class TapTarget : MonoBehaviour
{
    public bool IsPressed { get; private set; }       // 押している最中か
    public bool PressedThisFrame { get; private set; } // この1フレームで押された瞬間か

    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
        PressedThisFrame = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsPressed = false;
    }

    private void LateUpdate()
    {
        PressedThisFrame = false;
    }
}