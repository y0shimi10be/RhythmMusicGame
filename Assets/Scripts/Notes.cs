using UnityEngine;
using UnityEngine.InputSystem;

public class Notes : MonoBehaviour
{
    [SerializeField] protected float speed = 10f;
    [SerializeField] protected int points = 100;
    [SerializeField] protected TapTarget lineMainTap; // インスペクターでLineMainをセット可能
    protected int directions = 1; // ノーツの進行方向(正数は右方向、負数は左方向)
    protected Animator animator;
    protected bool isStopped = false; // 停止状態を管理するフラグ
    protected bool isJudged = false; // 判定済みかどうかを管理するフラグ
    protected bool isInGood = false;
    protected bool isInBad = false;



    protected virtual void Start()
    {
        animator = GetComponent<Animator>();

        if (lineMainTap == null)
        {
            lineMainTap = FindTapTargetByName("LineMain");
        }
    }

protected virtual void Update()
    {
        if (isStopped) return;

        MoveAndDestroy();

        bool isSpacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool isMousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool isLineMainTapped = lineMainTap != null && lineMainTap.PressedThisFrame;

        if (isMousePressed || isSpacePressed || isLineMainTapped)
        {
            JudgeInput();
        }
        else if (isInBad)
        {
            MissProcess();
        }
    }

    protected TapTarget FindTapTargetByName(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        return obj != null ? obj.GetComponent<TapTarget>() : null;
    }

    protected void MoveAndDestroy()
    {
        transform.Translate(speed * directions * Time.deltaTime, 0, 0);

        if (transform.position.x > 11)
        {
            Destroy(gameObject);
        }
    }

    protected void JudgeInput()
    {
        if (isInGood)
        {
            if (isJudged) return;

            FindFirstObjectByType<ScoreManager>().AddScore(points);

            animator.SetTrigger("NotesTap");

            isStopped = true;
            isJudged = true;

            Debug.Log("hit!");

            Destroy(gameObject, 1f);
        }
    }

    protected void MissProcess()
    {
        if (isJudged) return;

        animator.SetTrigger("NotesMiss");
        isJudged = true;

        Debug.Log("Bad....");
    }

    protected void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("JudgArea")) isInGood = true;
    }

    protected void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("JudgArea"))
        {
            isInGood = false;
            isInBad = true;
        }
    }
}