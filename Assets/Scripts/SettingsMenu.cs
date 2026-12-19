using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Opens and closes the Settings panel and saves the three settings.
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private Transform box;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private AudioSource music;

    private void Start()
    {
        // 1. Fill the quality list with the project's quality levels
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        // 2. Show the saved settings (or the default ones)
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 1f);
        musicToggle.isOn = PlayerPrefs.GetInt("Music", 1) == 1;
        qualityDropdown.value = PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());

        // 3. Use them now
        SetVolume(volumeSlider.value);
        SetMusic(musicToggle.isOn);
        SetQuality(qualityDropdown.value);

        // 4. Listen to the player's changes
        volumeSlider.onValueChanged.AddListener(SetVolume);
        musicToggle.onValueChanged.AddListener(SetMusic);
        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }

    private void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("Volume", volume);
    }

    private void SetMusic(bool isOn)
    {
        music.mute = isOn == false;
        PlayerPrefs.SetInt("Music", isOn ? 1 : 0);
    }

    private void SetQuality(int level)
    {
        QualitySettings.SetQualityLevel(level);
        PlayerPrefs.SetInt("Quality", level);
    }

    // Settingsbutton Click Open
    public void Open()
    {
        Invoke(nameof(Show), 0.2f);
    }

    // Settingsbackbutton Click Close
    public void Close()
    {
        panelGroup.DOFade(0f, 0.15f);
        box.DOScale(0.9f, 0.15f);
        Invoke(nameof(Hide), 0.15f);
    }

    // Pop and fade in
    private void Show()
    {
        panel.SetActive(true);
        panelGroup.alpha = 0f;
        box.localScale = Vector3.one * 0.8f;
        panelGroup.DOFade(1f, 0.3f);
        box.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
    }

    private void Hide()
    {
        panel.SetActive(false);
    }
}
