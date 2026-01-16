using UnityEngine;
using UnityEngine.UI;

public class SettingScript : MonoBehaviour {
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start() {
        // Load saved volume from PlayerPrefs and initialize sliders
        bgmSlider.value = PlayerPrefs.GetFloat(AudioManager.BgmVolumeKey, 1.0f);
        sfxSlider.value = PlayerPrefs.GetFloat(AudioManager.SfxVolumeKey, 1.0f);

        // Update the volume in AudioManager and UI
        AudioManager.Instance.SetBGMVolume(bgmSlider.value);
        AudioManager.Instance.SetSFXVolume(sfxSlider.value);

        // Add listeners to sliders to dynamically update volume
        bgmSlider.onValueChanged.AddListener(AudioManager.Instance.SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSFXVolume);
    }

    public void ToggleSettingsPanel() {
        if (settingsPanel != null) {
            // Toggle the active state
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
            settingsPanel.SetActive(!settingsPanel.activeSelf);
            Debug.Log($"Settings Panel is now {(settingsPanel.activeSelf ? "Active" : "Inactive")}.");
        } else {
            Debug.LogError("Settings Panel is not assigned in the Inspector!");
        }
    }

    public void ToggleSettingsOff() {
        if (settingsPanel != null) {
            settingsPanel.SetActive(false);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClickSFX);
            PlayerPrefs.Save();
            Debug.Log("Settings panel closed.");
        } else {
            Debug.LogError("Failed to close settings panel.");
        }
    }
}
