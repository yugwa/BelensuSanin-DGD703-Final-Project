using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private const float ClickDelay = 0.35f;

    [SerializeField] private CabinetIntro cabinetIntro;

    // Playbutton Click Playgame
    public void PlayGame()
    {
        cabinetIntro.StartIntro();
    }

    // Quitbutton Click Quitgame
    public void QuitGame()
    {
        Invoke(nameof(Quit), ClickDelay);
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
