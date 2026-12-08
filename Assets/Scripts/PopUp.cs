using DG.Tweening;
using UnityEngine;

// A paper object stands up from the book when the game starts.
public class PopUp : MonoBehaviour
{
    [SerializeField] private float delay;

    private void Start()
    {
        transform.localScale = new Vector3(1f, 0f, 1f);
        transform.DOScaleY(1f, 0.5f).SetDelay(delay).SetEase(Ease.OutBack);
    }
}
