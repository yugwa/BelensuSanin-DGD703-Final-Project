using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// Stops and continues the game.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Transform pauseBox;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameManager gameManager;

    private void Update()
    {
        if (gameManager.IsOver || settingsPanel.activeSelf) return;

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

        // SetUpdate(true): the animation plays while the game is stopped
        pauseBox.localScale = Vector3.one * 0.8f;
        pauseBox.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    // Resumebutton Click Resume
    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
