using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class TimelineDirector : MonoBehaviour
{
    [SerializeField] private PlayableDirector playableDirector;
    [SerializeField] private string resultSceneName = "ResultScene";

    private bool isTransitioning = false;

    private void OnEnable()
    {
        if (playableDirector != null)
        {
            playableDirector.stopped += OnTimelineStopped;
        }
    }

    private void OnDisable()
    {
        if (playableDirector != null)
        {
            playableDirector.stopped -= OnTimelineStopped;
        }
    }

    private void Start()
    {
        if (playableDirector == null)
        {
            Debug.LogError("PlayableDirector が設定されていません。");
            return;
        }

        if (!MusicDecider.HasSelectedMusic)
        {
            Debug.LogWarning("選択された曲データがありません。インスペクタ上の既存Timelineがあればそのまま再生します。");
            if (playableDirector.playableAsset != null)
            {
                playableDirector.Play();
            }
            return;
        }

        var selectedMusic = MusicDecider.SelectedMusic;

        if (selectedMusic.timeline == null)
        {
            Debug.LogError($"曲「{selectedMusic.musicTitle}」に TimelineAsset が設定されていません。");
            return;
        }

        // 選択された曲のTimelineをセットして再生
        playableDirector.playableAsset = selectedMusic.timeline;
        playableDirector.Play();
    }

    // Timelineの再生が終了（または停止）したときに呼ばれる
    private void OnTimelineStopped(PlayableDirector director)
    {
        if (director != playableDirector || isTransitioning) return;

        isTransitioning = true;
        SceneManager.LoadScene(resultSceneName);
    }
}