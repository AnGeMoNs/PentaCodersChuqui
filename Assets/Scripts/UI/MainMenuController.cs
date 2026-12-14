using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Logica de botones y ajustes del menu principal
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string firstLevelSceneName = "HospitalNivel1";
    public GameObject controlsPanel;
    public Slider volumeSlider;
    public Slider brightnessSlider;
    public AudioClip menuMusicClip;
    public AudioClip buttonClickClip;

    private AudioManager audioMgr;

    private void Start()
    {
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        DisplaySettings.ResetCache();
        DisplaySettings.ApplySavedBrightness();

        audioMgr = AudioManager.Instance;
        controlsPanel.SetActive(false);
        brightnessSlider = BrightnessSliderFactory.Ensure(brightnessSlider, volumeSlider, OnBrightnessChanged);
        audioMgr.PlayMusic(menuMusicClip, 0.5f);

        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(audioMgr.CurrentVolume);
        if (brightnessSlider != null)
            brightnessSlider.SetValueWithoutNotify(DisplaySettings.CurrentBrightness);
    }

    private void Update()
    {
        if (controlsPanel.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            ToggleControlsPanel();
    }

    public void PlayGame()
    {
        audioMgr.PlaySFX(buttonClickClip);
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void ToggleControlsPanel()
    {
        audioMgr.PlaySFX(buttonClickClip);
        controlsPanel.SetActive(!controlsPanel.activeSelf);
    }

    public void OnVolumeChanged(float value) => audioMgr.SetMasterVolume(value);
    public void OnBrightnessChanged(float value) => DisplaySettings.SetBrightness(value);

    public void QuitGame()
    {
        audioMgr.PlaySFX(buttonClickClip);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
