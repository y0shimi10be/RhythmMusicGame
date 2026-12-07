using TMPro;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class MusicSwitcher : MonoBehaviour
{
    // 難易度の定義
    public enum MusicLevel
    {
        Easy,
        Normal,
        Hard
    }

    // 曲名と歌手名を1セットにするための定義
    [System.Serializable]
    public struct MusicData
    {
        public string musicTitle;  // 曲名
        public string artistName; // 歌手名
        public string playTime; // プレイ時間
        public Sprite jacketImage; // ジャケット画像
        public MusicLevel musicLevel; // 難易度
        public AudioClip audioClip; // 曲の音声データ（セット用）
        public TimelineAsset timeline; // タイムラインデータ
        public TextAsset chart; // NotesRecorderで保存したJson
    }

    [Header("UIの要素")]
    [SerializeField] private TMP_Text musicTitle;   // 曲名 のテキスト
    [SerializeField] private TMP_Text artistName; // 歌手名 のテキスト
    [SerializeField] private TMP_Text playTime; //プレイ時間 のテキスト
    [SerializeField] private TMP_Text musicLevel; // 難易度 のテキスト
    [SerializeField] private Image jacketDisplay; // ジャケット表示用のイメージ

    [Header("プレビュー再生")]
    [SerializeField] private MusicPlayer musicPlayer;

    [Header("曲データの一覧")]
    [SerializeField] private MusicData[] musics;

    private int currentIndex = 0;

    private void Start()
    {
        // 最初の曲（0番目）を表示する
        UpdateDisplay();
    }


    // 「次の曲」ボタンから呼ぶ
    public void NextMusic()
    {
        if (musics == null || musics.Length == 0) return;

        currentIndex = (currentIndex + 1) % musics.Length;
        UpdateDisplay();
    }

    // 「前の曲」ボタンから呼ぶ
    public void PrevMusic()
    {
        if (musics == null || musics.Length == 0) return;

        currentIndex = (currentIndex - 1 + musics.Length) % musics.Length;
        UpdateDisplay();
    }


    // テキストと画像を更新する処理
    private void UpdateDisplay()
    {
        if (musics == null || musics.Length == 0) return;

        MusicData current = musics[currentIndex];

        musicTitle.text = current.musicTitle;
        artistName.text = current.artistName;
        playTime.text = current.playTime;
        jacketDisplay.sprite = current.jacketImage;

        if (musicLevel != null)
        {
            musicLevel.text = GetMusicLevelLabel(current.musicLevel);
            musicLevel.color = GetMusicLevelColor(current.musicLevel); 
        }

        // 選択中の曲を自動再生
        if (musicPlayer != null)
        {
            musicPlayer.PlayMusic(current);
        }
    }

    // 難易度Enumを表示用文字列に変換
    private string GetMusicLevelLabel(MusicLevel musicLevel)
    {
        return musicLevel switch
        {
            MusicLevel.Easy => "EASY",
            MusicLevel.Normal => "NORMAL",
            MusicLevel.Hard => "HARD",
            _ => musicLevel.ToString()
        };
    }

    // 難易度Enumに応じた文字色を返す
    private Color GetMusicLevelColor(MusicLevel level)
    {
        return level switch
        {
            MusicLevel.Easy => new Color(0.2f, 0.6f, 1.0f),   // 青
            MusicLevel.Normal => new Color(1.0f, 0.85f, 0.1f), // 黄色
            MusicLevel.Hard => new Color(1.0f, 0.25f, 0.25f), // 赤
            _ => Color.white
        };
    }

    public bool HasMusic()
    {
        return musics != null && musics.Length > 0;
    }

    // 他のスクリプトから「今選ばれている曲データ」を取得したい時用
    public MusicData GetCurrentMusic()
    {
        return musics[currentIndex];
    }
}
