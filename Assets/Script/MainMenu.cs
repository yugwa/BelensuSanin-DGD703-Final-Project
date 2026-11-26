using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // PlayButton > OnClick() > PlayGame
    public void PlayGame()
    {
        SceneManager.LoadScene("PlayScene");
    }

    // QuitButton > OnClick > QuitGame
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
