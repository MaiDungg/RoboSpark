using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Các nguồn phát riêng biệt")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource uiClickSource;

    [Header("Nhạc nền (tùy chọn)")]
    public AudioClip backgroundMusic;

    [Header("Âm thanh nút bấm UI")]
    public AudioClip buttonClickClip;

    [Header("Audio Mixer (Tùy chọn)")]
    public AudioMixer audioMixer;
    public string musicExposedParam = "MusicVol";
    public string sfxExposedParam = "SFXVol";

    public const string MUSIC_VOL_KEY = "MusicVolume";
    public const string SFX_VOL_KEY = "SfxVolume";

    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }

    private readonly List<Button> _boundButtons = new List<Button>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        BindButtonsInActiveScene();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindButtons();
    }

    private void Start()
    {
        ApplyVolumes();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyVolumes();
        BindButtonsInActiveScene();
    }

    public void BindButtonsInActiveScene()
    {
        UnbindButtons();

        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button btn in buttons)
        {
            if (btn == null) continue;

            btn.onClick.AddListener(HandleButtonClick);
            _boundButtons.Add(btn);
        }
    }

    private void HandleButtonClick()
    {
        if (this == null || !isActiveAndEnabled) return;
        PlayButtonClick();
    }

    private void UnbindButtons()
    {
        for (int i = 0; i < _boundButtons.Count; i++)
        {
            Button btn = _boundButtons[i];
            if (btn != null)
            {
                btn.onClick.RemoveListener(HandleButtonClick);
            }
        }
        _boundButtons.Clear();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        ApplyMusicVolume();
        PlayerPrefs.SetFloat(MUSIC_VOL_KEY, MusicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        ApplySfxVolume();
        PlayerPrefs.SetFloat(SFX_VOL_KEY, SfxVolume);
        PlayerPrefs.Save();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        if (!sfxSource.enabled) sfxSource.enabled = true;

        bool usingMixer = audioMixer != null && !string.IsNullOrEmpty(sfxExposedParam);
        float volScale = usingMixer ? 1f : SfxVolume;
        sfxSource.PlayOneShot(clip, volScale);
    }

    // Phát tiếng nút bấm qua uiClickSource riêng (fallback sang sfxSource nếu chưa gán)
    public void PlayButtonClick()
    {
        PlayClickClip(buttonClickClip);
    }

    public void PlayButtonClick(AudioClip customClip)
    {
        AudioClip clipToPlay = customClip != null ? customClip : buttonClickClip;
        PlayClickClip(clipToPlay);
    }

    private void PlayClickClip(AudioClip clip)
    {
        if (clip == null) return;

        AudioSource targetSource = uiClickSource != null ? uiClickSource : sfxSource;
        if (targetSource == null) return;

        if (!targetSource.gameObject.activeSelf)
        {
            targetSource.gameObject.SetActive(true);
        }
        if (!targetSource.enabled)
        {
            targetSource.enabled = true;
        }

        // Kiểm tra chắc chắn component đang thực sự active & enabled trong Hierarchy
        if (!targetSource.isActiveAndEnabled) return;

        bool usingMixer = audioMixer != null && !string.IsNullOrEmpty(sfxExposedParam);
        float volScale = usingMixer ? 1f : SfxVolume;
        targetSource.PlayOneShot(clip, volScale);
    }

    private void ApplyVolumes()
    {
        ApplyMusicVolume();
        ApplySfxVolume();
    }

    private void ApplyMusicVolume()
    {
        if (audioMixer != null && !string.IsNullOrEmpty(musicExposedParam))
        {
            float db = SliderToDecibel(MusicVolume);
            audioMixer.SetFloat(musicExposedParam, db);
            if (musicSource != null) musicSource.volume = 1f;
        }
        else if (musicSource != null)
        {
            musicSource.volume = MusicVolume;
        }
    }

    private void ApplySfxVolume()
    {
        if (audioMixer != null && !string.IsNullOrEmpty(sfxExposedParam))
        {
            float db = SliderToDecibel(SfxVolume);
            audioMixer.SetFloat(sfxExposedParam, db);
            if (sfxSource != null) sfxSource.volume = 1f;
            if (uiClickSource != null) uiClickSource.volume = 1f;
        }
        else
        {
            if (sfxSource != null) sfxSource.volume = SfxVolume;
            if (uiClickSource != null) uiClickSource.volume = SfxVolume;
        }
    }

    private float SliderToDecibel(float value)
    {
        return value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}