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

        if (((Keyboard.current.spaceKey.isPressed || Mouse.current.leftButton.wasPressedThisFrame)
            && Keyboard.current.fKey.wasPressedThisFrame) ||　// Spaceキー押しながら+Fキー押した時
            ((Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
            && Keyboard.current.fKey.isPressed) 　// Fキー押しながら+Spaceキー押した時
            )
        {
            JudgeInput();
        }
        else if (isInBad)
        {
            MissProcess();
        }
    }
}