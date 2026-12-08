using TMPro;
using UnityEngine;

// Shows a message on a big paper.
public class NotePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text noteText;

    public void Show(string message)
    {
        noteText.text = message;
        gameObject.SetActive(true);
    }

    // Closebutton Click Hide
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
