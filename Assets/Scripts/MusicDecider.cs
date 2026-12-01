using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicDecider : MonoBehaviour
{
    // 選択された曲データを保持（別シーンからも参照可能）
    public static MusicSwitcher.MusicData SelectedMusic { get; private set; }
    public static bool HasSelectedMusic { get; private set; }

    [SerializeField] private MusicSwitcher musicSwitcher;
    [SerializeField] private MusicPlayer previewPlayer;
    [SerializeField] private string nextSceneName = "InGameScene";


    // 選択中の曲データを確定して保存する（SceneDirector からも呼べる）
    public static void SetSelectedMusic(MusicSwitcher.MusicData music)
    {
        SelectedMusic = music;
        HasSelectedMusic = true;
    }

    // 「プレイ（決定）ボタン」の On Click () から呼ぶ
    public void DecideAndMoveScene()
    {
        if (musicSwitcher == null || !musicSwitcher.HasMusic())
        {
            Debug.LogWarning("曲データが設定されていません。");
            return;
        }

        if (previewPlayer != null)
        {
            previewPlayer.StopPreview();
        }

        SelectedMusic = musicSwitcher.GetCurrentMusic();
        HasSelectedMusic = true;

        SceneManager.LoadScene(nextSceneName);
    }
}