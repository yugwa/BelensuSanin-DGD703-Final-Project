using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Opens and closes the Settings panel and saves the three settings.
public class SettingsMenu : MonoBehaviour
{
    private const int MaxLevel = 5;

    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private Transform box;

    [SerializeField] private Image[] soundDots;
    [SerializeField] private Image[] musicDots;
    [SerializeField] private Sprite dotOn;
    [SerializeField] private Sprite dotOff;
    [SerializeField] private TMP_Text qualityText;
    [SerializeField] private AudioSource music;

    private int soundLevel;
    private int musicLevel;
    private int quality;

    // Load the saved settings
    private void Start()
    {
        soundLevel = PlayerPrefs.GetInt("SoundLevel", MaxLevel);
        musicLevel = PlayerPrefs.GetInt("MusicLevel", MaxLevel);
        quality = PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel());
        ApplySettings();
    }

    // Minus button: -1, plus button: +1
    public void ChangeSound(int amount)
    {
        soundLevel = Mathf.Clamp(soundLevel + amount, 0, MaxLevel);
        PlayerPrefs.SetInt("SoundLevel", soundLevel);
        ApplySettings();
    }

    public void ChangeMusic(int amount)
    {
        musicLevel = Mathf.Clamp(musicLevel + amount, 0, MaxLevel);
        PlayerPrefs.SetInt("MusicLevel", musicLevel);
        ApplySettings();
    }

    // Left arrow: -1, right arrow: +1
    public void ChangeQuality(int amount)
    {
        int count = QualitySettings.names.Length;
        quality = (quality + amount + count) % count;
        PlayerPrefs.SetInt("Quality", quality);
        ApplySettings();
    }

    private void ApplySettings()
    {
        AudioListener.volume = (float)soundLevel / MaxLevel;
        if (music != null) music.volume = (float)musicLevel / MaxLevel; // only the Main Menu has music
        QualitySettings.SetQualityLevel(quality);

        ShowDots(soundDots, soundLevel);
        ShowDots(musicDots, musicLevel);
        qualityText.text = QualitySettings.names[quality].ToUpperInvariant();
    }

    // Level 3 means: 3 dots on, 2 dots off. A dot that changes punches.
    private void ShowDots(Image[] dots, int level)
    {
        for (int i = 0; i < dots.Length; i++)
        {
            Sprite sprite = i < level ? dotOn : dotOff;
            if (dots[i].sprite == sprite) continue;

            dots[i].sprite = sprite;
            dots[i].transform.DOComplete();
            dots[i].transform.DOPunchScale(Vector3.one * 0.4f, 0.3f).SetUpdate(true);
        }
    }

    // Settingsbutton Click Open
    public void Open()
    {
        StartCoroutine(Show());
    }

    // Backbutton and Closebutton Click Close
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
