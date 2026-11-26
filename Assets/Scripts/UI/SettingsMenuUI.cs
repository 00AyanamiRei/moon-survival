using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// User interface for adjusting the volume
/// Tori sliders for Master, Music and SFX
/// </summary>
public class SettingsMenuUI : MonoBehaviour
{
    private Slider masterVolumeSlider;
    private Slider musicVolumeSlider;
    private Slider sfxVolumeSlider;

    private TextMeshProUGUI masterVolumeText;
    private TextMeshProUGUI musicVolumeText;
    private TextMeshProUGUI sfxVolumeText;

    [SerializeField] private Button backButton;

    private AudioManager audioManager;

    private void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        MenuManager menuManager = FindObjectOfType<MenuManager>();

        if (audioManager == null)
        {
            Debug.LogError("[SettingsMenuUI] AudioManager не знайдений!");
            enabled = false;
            return;
        }

        Slider[] sliders = GetComponentsInChildren<Slider>();
        TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();

        foreach (Slider slider in sliders)
        {
            if (slider.name == "MasterSlider")
                masterVolumeSlider = slider;
            else if (slider.name == "MusicSlider")
                musicVolumeSlider = slider;
            else if (slider.name == "SFXSlider")
                sfxVolumeSlider = slider;
        }

        foreach (TextMeshProUGUI text in texts)
        {
            if (text.name == "MasterPercentText")
                masterVolumeText = text;
            else if (text.name == "MusicPercentText")
                musicVolumeText = text;
            else if (text.name == "SFXPercentText")
                sfxVolumeText = text;
        }

        if (masterVolumeSlider == null || musicVolumeSlider == null || sfxVolumeSlider == null)
        {
            Debug.LogError("[SettingsMenuUI] Tidak semua volume sliders ditemukan!");
            return;
        }

        masterVolumeSlider.value = audioManager.GetMasterVolume();
        musicVolumeSlider.value = audioManager.GetMusicVolume();
        sfxVolumeSlider.value = audioManager.GetSFXVolume();

        masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

        if (backButton != null && menuManager != null)
            backButton.onClick.AddListener(() => menuManager.OnSettingsBackButtonClicked());


        UpdateVolumeTexts();
    }

    private void OnMasterVolumeChanged(float value)
    {
        if (audioManager != null)
        {
            audioManager.SetMasterVolume(value);
            UpdateVolumeTexts();
        }
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (audioManager != null)
        {
            audioManager.SetMusicVolume(value);
            UpdateVolumeTexts();
        }
    }

    private void OnSFXVolumeChanged(float value)
    {
        if (audioManager != null)
        {
            audioManager.SetSFXVolume(value);
            UpdateVolumeTexts();
        }
    }

    private void UpdateVolumeTexts()
    {
        if (audioManager == null)
            return;

        if (masterVolumeText != null)
            masterVolumeText.text = $"{(int)(audioManager.GetMasterVolume() * 100)}%";
        if (musicVolumeText != null)
            musicVolumeText.text = $"{(int)(audioManager.GetMusicVolume() * 100)}%";
        if (sfxVolumeText != null)
            sfxVolumeText.text = $"{(int)(audioManager.GetSFXVolume() * 100)}%";
    }
}

