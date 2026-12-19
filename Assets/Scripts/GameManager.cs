using DG.Tweening;
using TMPro;
using UnityEngine;

// Counts the time, the lives and the clues. Ends the game.
public class GameManager : MonoBehaviour
{
    [SerializeField] private float timeLeft = 300f;
    [SerializeField] private int lives = 3;

    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text keyText;
    [SerializeField] private NotePanel notePanel;

    [SerializeField] private GameObject endPanel;
    [SerializeField] private CanvasGroup endGroup;
    [SerializeField] private Transform endBox;
    [SerializeField] private TMP_Text endTitleText;
    [SerializeField] private TMP_Text endInfoText;

    [HideInInspector] public bool HasKey;
    [HideInInspector] public bool IsOver;

    private int clues;

    private void Update()
    {
        if (IsOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame("STILL LOCKED IN");
        }
        timeText.text = GetTime();
    }

    public void AddClue()
    {
        clues++;
    }

    // Vase Click Takekey
    public void TakeKey()
    {
        HasKey = true;
        keyText.text = "KEY";
        notePanel.Show("You found a small key!");
    }

    public void LoseLife()
    {
        lives--;
        livesText.text = "LIVES " + lives;
        livesText.transform.DOComplete();
        livesText.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f);

        if (lives == 0)
        {
            EndGame("STILL LOCKED IN");
        }
    }

    public void Win()
    {
        EndGame("YOU ESCAPED");
    }

    private void EndGame(string title)
    {
        IsOver = true;
        endTitleText.text = title;
        endInfoText.text = "Clues: " + clues + "/5\nTime left: " + GetTime();
        endPanel.SetActive(true);
        endGroup.alpha = 0f;
        endGroup.DOFade(1f, 0.3f);
        endBox.localScale = Vector3.zero;
        endBox.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
    }

    private string GetTime()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        return seconds / 60 + ":" + (seconds % 60).ToString("00");
    }
}
