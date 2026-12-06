using UnityEngine;
using UnityEngine.InputSystem;

public class NotesDouble : Notes
{
    [SerializeField] private TapTarget leftButtonTap;

    protected override void Start()
    {
        base.Start();
        points = 200;

        if (leftButtonTap == null)
        {
            leftButtonTap = FindTapTargetByName("LeftButton");
        }
    }

    protected override void Update()
    {
        if (isStopped) return;

        MoveAndDestroy();

        // ブラウザ用：(Space または 左クリック) + Fキー（どちらかが押下中ならOK）
        bool spaceDown = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool spaceHold = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
        bool mouseDown = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool fDown = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        bool fHold = Keyboard.current != null && Keyboard.current.fKey.isPressed;

        bool primaryDown = spaceDown || mouseDown;
        bool primaryHold = spaceHold || mouseDown; // 左クリックは押した瞬間判定（必要なら isPressed にも変更可）

        bool isBrowserCombo = (primaryHold && fDown) || (primaryDown && fHold);

        // スマホ用：LineMain と LeftButton のどちらか押下中に、もう片方を押したとき
        bool lineMainDown = lineMainTap != null && lineMainTap.PressedThisFrame;
        bool lineMainHold = lineMainTap != null && lineMainTap.IsPressed;
        bool leftBtnDown = leftButtonTap != null && leftButtonTap.PressedThisFrame;
        bool leftBtnHold = leftButtonTap != null && leftButtonTap.IsPressed;

        bool isMobileCombo = (lineMainHold && leftBtnDown) || (lineMainDown && leftBtnHold);

        if (isBrowserCombo || isMobileCombo)
        {
            JudgeInput();
        }
        else if (isInBad)
        {
            MissProcess();
        }
    }
}