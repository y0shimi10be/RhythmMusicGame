using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "IngameScene";
    [SerializeField] private TextMeshProUGUI scoreNum;
    [SerializeField] private string scoreNumObjectName = "ScoreNum"; // ヒエラルキー上のオブジェクト名
    public static ScoreManager Instance { get; private set; }
    public int score { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindScoreNum();

        if (scene.name == gameSceneName)
        {
            ResetScore();
        }
        else
        {
            UpdateScoreUI();
        }
    }

    void Start()
    {
        scoreNum.text = score.ToString();
    }

    // シーン内からテキストを探して割り当てる
    private void FindScoreNum()
    {
        GameObject obj = GameObject.Find(scoreNumObjectName);
        if (obj != null)
        {
            scoreNum = obj.GetComponent<TextMeshProUGUI>();
        }
    }



    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }
    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreNum != null)
        {
            scoreNum.text = score.ToString();
        }
    }
}