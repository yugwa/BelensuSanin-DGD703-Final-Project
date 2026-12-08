using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float strength = 0.18f;
    [SerializeField] private float duration = 0.3f;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    private void Punch()
    {
        transform.DOComplete();
        transform.DOPunchScale(Vector3.one * strength, duration).SetUpdate(true);
    }
}
