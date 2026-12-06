using UnityEngine;

public class InputReceiver : MonoBehaviour
{
    public static InputReceiver Instance { get; private set; }

    public bool LineMainClickedThisFrame { get; private set; }
    public bool LeftButtonClickedThisFrame { get; private set; }

    private float lastLineMainClickTime = -10f;
    private float lastLeftButtonClickTime = -10f;

    [SerializeField] private float comboWindowSeconds = 0.25f; // 同時押しとみなす猶予時間

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void LateUpdate()
    {
        LineMainClickedThisFrame = false;
        LeftButtonClickedThisFrame = false;
    }

    public void OnLineMainClick()
    {
        LineMainClickedThisFrame = true;
        lastLineMainClickTime = Time.unscaledTime;
    }

    public void OnLeftButtonClick()
    {
        LeftButtonClickedThisFrame = true;
        lastLeftButtonClickTime = Time.unscaledTime;
    }

    // 片方を押したあと、指定秒数以内にもう片方を押したら true
    public bool IsMobileDoubleTriggered()
    {
        if (!LineMainClickedThisFrame && !LeftButtonClickedThisFrame) return false;

        return Mathf.Abs(lastLineMainClickTime - lastLeftButtonClickTime) <= comboWindowSeconds;
    }
}
