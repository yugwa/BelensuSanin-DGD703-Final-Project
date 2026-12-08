using DG.Tweening;
using TMPro;
using UnityEngine;

// The four digit lock on the door.
public class DoorLock : MonoBehaviour
{
    [SerializeField] private string correctCode = "5371";
    [SerializeField] private TMP_Text[] digitTexts;
    [SerializeField] private RectTransform lockBox;
    [SerializeField] private GameManager gameManager;

    private int[] digits = new int[4];

    // Digitbuttons Click Changedigit: 0, 1, 2 ... 9, 0
    public void ChangeDigit(int index)
    {
        digits[index]++;
        if (digits[index] == 10)
        {
            digits[index] = 0;
        }
        digitTexts[index].text = digits[index].ToString();
    }

    // Openbutton Click Tryopen
    public void TryOpen()
    {
        string code = "" + digits[0] + digits[1] + digits[2] + digits[3];

        if (code == correctCode)
        {
            gameManager.Win();
        }
        else
        {
            lockBox.DOComplete();
            lockBox.DOShakeAnchorPos(0.4f, 30f, 25);
            gameManager.LoseLife();
        }
    }
}
