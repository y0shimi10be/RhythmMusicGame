using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    // 指定した曲データを再生する
    public void PlayMusic(MusicSwitcher.MusicData music, bool restartIfSameClip = true)
    {
        if (audioSource == null) return;

        if (music.audioClip == null)
        {
            audioSource.Stop();
            audioSource.clip = null;
            return;
        }

        // 同じクリップで、頭から再生し直さない指定なら何もしない
        if (!restartIfSameClip && audioSource.clip == music.audioClip && audioSource.isPlaying)
        {
            return;
        }

        audioSource.Stop();
        audioSource.clip = music.audioClip;
        audioSource.Play();
    }

    // プレビュー再生を止める（シーン遷移時などに呼ぶ）
    public void StopPreview()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}