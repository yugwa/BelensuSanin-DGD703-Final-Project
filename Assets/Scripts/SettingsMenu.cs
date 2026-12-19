using System.Collections;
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
        // Only the Main Menu has music
        if (music != null) music.mute = isOn == false;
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
        StartCoroutine(Show());
    }

    // Settingsbackbutton Click Close
    public void Close()
    {
        StartCoroutine(Hide());
    }

    // Realtime and SetUpdate(true): the panel also works while the game is paused
    private IEnumerator Show()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        panel.SetActive(true);
        panelGroup.alpha = 0f;
        box.localScale = Vector3.one * 0.8f;
        panelGroup.DOFade(1f, 0.3f).SetUpdate(true);
        box.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    private IEnumerator Hide()
    {
        panelGroup.DOFade(0f, 0.15f).SetUpdate(true);
        box.DOScale(0.9f, 0.15f).SetUpdate(true);
        yield return new WaitForSecondsRealtime(0.15f);
        panel.SetActive(false);
    }
}
