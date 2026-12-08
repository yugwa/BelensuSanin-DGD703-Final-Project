using UnityEngine;
using UnityEngine.InputSystem;

// Stops and continues the game.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameManager gameManager;

    private void Update()
    {
        if (gameManager.IsOver) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausePanel.activeSelf) Resume();
            else Pause();
        }
    }

    // Pausebutton Click Pause
    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Resumebutton Click Resume
    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
