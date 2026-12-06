using UnityEngine;
using UnityEngine.InputSystem;

public class NotesDouble : Notes
{
    protected override void Start()
    {
        base.Start();
        points = 200;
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
        bool primaryHold = spaceHold || mouseDown;
        bool isBrowserCombo = (primaryHold && fDown) || (primaryDown && fHold);

        // スマホ用：LineMain と LeftButton のどちらかを押したあと、もう片方を押したとき
        bool isMobileCombo = InputReceiver.Instance != null && InputReceiver.Instance.IsMobileDoubleTriggered();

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