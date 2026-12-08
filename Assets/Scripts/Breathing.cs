using DG.Tweening;
using UnityEngine;

public class Breathing : MonoBehaviour
{
    [SerializeField] private float scale = 1.05f;
    [SerializeField] private float duration = 1.6f;


    private void OnEnable()
    {
        transform.DOScale(scale, duration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    // Stop and go back to normal size
    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
    }
}
