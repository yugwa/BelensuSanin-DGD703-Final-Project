using DG.Tweening;
using TMPro;
using UnityEngine;

// An object in the room that hides a clue.
public class Clue : MonoBehaviour
{
    [SerializeField, TextArea] private string message;
    [SerializeField] private bool needsKey;
    [SerializeField] private TMP_Text slotText;
    [SerializeField] private NotePanel notePanel;
    [SerializeField] private GameManager gameManager;

    private bool isFound;

    public void Search()
    {
        if (needsKey && gameManager.HasKey == false)
        {
            notePanel.Show("It is locked.");
            return;
        }

        notePanel.Show(message);

        if (isFound == false)
        {
            isFound = true;
            slotText.text = message;
            slotText.transform.DOPunchScale(Vector3.one * 0.4f, 0.4f);
            gameManager.AddClue();
        }
    }
}
