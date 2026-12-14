using UnityEngine;
using UnityEngine.UI;

// Controla las acciones y sliders dentro del panel de pausa
public class PauseMenuController : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider brightnessSlider;
    public AudioClip buttonClickClip;

    private void OnEnable()
    {
        brightnessSlider = BrightnessSliderFactory.Ensure(brightnessSlider, volumeSlider, OnBrightnessChanged, -66f, 90f);
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(AudioManager.Instance.CurrentVolume);
        if (brightnessSlider != null)
            brightnessSlider.SetValueWithoutNotify(DisplaySettings.CurrentBrightness);
    }

    public void ResumeGame()
    {
        AudioManager.Instance.PlaySFX(buttonClickClip);
        GameManager.Instance.ResumeGame();
    }

    public void RestartLevel()
    {
        AudioManager.Instance.PlaySFX(buttonClickClip);
        GameManager.Instance.RestartLevel();
    }

    public void ReturnToMainMenu()
    {
        AudioManager.Instance.PlaySFX(buttonClickClip);
        GameManager.Instance.LoadMainMenu();
    }

    public void OnVolumeChanged(float value) => AudioManager.Instance.SetMasterVolume(value);
    public void OnBrightnessChanged(float value) => DisplaySettings.SetBrightness(value);
}
