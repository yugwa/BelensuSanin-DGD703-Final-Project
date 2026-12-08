using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private const float ClickDelay = 0.35f;

    [SerializeField] private CabinetIntro cabinetIntro;
    [SerializeField] private GameObject settingsPanel;

    // Playbutton Click Playgame
    public void PlayGame()
    {
        cabinetIntro.StartIntro();
    }

    // Settingsbutton Click Opensettings
    public void OpenSettings()
    {
        Invoke(nameof(ShowSettings), ClickDelay);
    }

    // Settingsbackbutton Click Closesettings
    public void CloseSettings()
    {
        Invoke(nameof(HideSettings), ClickDelay);
    }

    // Quitbutton Click Quitgame
    public void QuitGame()
    {
        Invoke(nameof(Quit), ClickDelay);
    }

    private void ShowSettings()
    {
        settingsPanel.SetActive(true);
    }

    private void HideSettings()
    {
        settingsPanel.SetActive(false);
    }

    private void Quit()
    {
        Debug.Log("Quit Game");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
