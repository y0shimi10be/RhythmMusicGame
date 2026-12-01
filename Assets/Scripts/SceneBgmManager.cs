using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneBgmManager : MonoBehaviour
{
    public static SceneBgmManager Instance { get; private set; }

    [Serializable]
    public struct SceneBgmEntry
    {
        public string sceneName;   // 対象シーン名（Build Settings と一致させる）
        public AudioClip bgmClip;  // そのシーンで流す曲（空なら無音・停止）
        public bool loop;          // ループ再生するか
    }

    [Header("BGM再生用")]
    [SerializeField] private AudioSource bgmSource;

    [Header("シーンごとのBGM設定")]
    [SerializeField] private SceneBgmEntry[] sceneBgms;

    [Header("デフォルトBGM（リストにシーン毎の指定が無ければこのBGMが流れる）")]
    [SerializeField] private AudioClip defaultBgmClip;
    [SerializeField] private bool defaultLoop = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            bgmSource = GetComponent<AudioSource>();
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
            }
        }

        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        ApplyBgmForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyBgmForScene(scene.name);
    }

    public void ApplyBgmForScene(string sceneName)
    {
        if (bgmSource == null) return;

        // シーン別リストから一致するものを探す
        if (sceneBgms != null)
        {
            foreach (var entry in sceneBgms)
            {
                if (entry.sceneName == sceneName)
                {
                    PlayClip(entry.bgmClip, entry.loop);
                    return;
                }
            }
        }

        // リストにないシーンはデフォルトBGM（未設定なら停止）
        PlayClip(defaultBgmClip, defaultLoop);
    }

    private void PlayClip(AudioClip targetClip, bool loop)
    {
        if (targetClip == null)
        {
            StopBgm();
            return;
        }

        // すでに同じ曲が鳴っているなら途中から継続
        if (bgmSource.clip == targetClip && bgmSource.isPlaying)
        {
            bgmSource.loop = loop;
            return;
        }

        bgmSource.Stop();
        bgmSource.clip = targetClip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void StopBgm()
    {
        if (bgmSource != null && bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
    }
}