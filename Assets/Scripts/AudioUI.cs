using UnityEngine;
using UnityEngine.UI;

public class VolumeUI : MonoBehaviour
{
    [Header("Kéo 2 thanh Slider trong Scene hiện tại")]
    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        float savedMusic = AudioManager.Instance != null
            ? AudioManager.Instance.MusicVolume
            : PlayerPrefs.GetFloat(AudioManager.MUSIC_VOL_KEY, 1f);

        float savedSfx = AudioManager.Instance != null
            ? AudioManager.Instance.SfxVolume
            : PlayerPrefs.GetFloat(AudioManager.SFX_VOL_KEY, 1f);

        if (musicSlider != null)
        {
            musicSlider.SetValueWithoutNotify(savedMusic);
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(savedSfx);
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }

    private void OnMusicSliderChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(AudioManager.MUSIC_VOL_KEY, value);
            PlayerPrefs.Save();
        }
    }

    private void OnSfxSliderChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(AudioManager.SFX_VOL_KEY, value);
            PlayerPrefs.Save();
        }
    }
}