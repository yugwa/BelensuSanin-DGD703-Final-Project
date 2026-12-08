using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Play the menu fades, the key opens the cabinet, the books and notes appear.
public class CabinetIntro : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup backGroup;
    [SerializeField] private CanvasGroup contentGroup;

    [SerializeField] private RectTransform cabinet;
    [SerializeField] private RectTransform cabinetLight;
    [SerializeField] private Image cabinetImage;
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameTime = 0.16f;

    [SerializeField] private CabinetKey key;
    [SerializeField] private Vector2 keyReadyPosition;

    private void Start()
    {
        Hide(backGroup);
        Hide(contentGroup);
    }

    public void StartIntro()
    {
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // 1. Hide the menu
        menuGroup.interactable = false;
        yield return new WaitForSeconds(0.3f);
        menuGroup.DOFade(0f, 0.3f);
        yield return new WaitForSeconds(0.3f);
        Hide(menuGroup);

        // 2. Move the cabinet to the center
        Vector2 center = new Vector2(0.5f, 0.5f);
        cabinet.DOAnchorMin(center, 0.7f);
        cabinet.DOAnchorMax(center, 0.7f);
        cabinet.DOAnchorPos(Vector2.zero, 0.7f);
        cabinet.DOScale(1.2f, 0.7f);
        key.Rect.DOAnchorPos(keyReadyPosition, 0.7f);
        yield return new WaitForSeconds(0.7f);

        // 3. Wait until the player uses the key
        Show(backGroup);
        key.Activate();
        while (key.IsUsed == false)
        {
            yield return null;
        }

        // 4. Shake the cabinet
        cabinet.DOShakeAnchorPos(0.4f, 14f, 25);
        yield return new WaitForSeconds(0.4f);
        key.gameObject.SetActive(false);

        // 5. Play the drawings one by one
        cabinetLight.DOScale(1.75f, 0.5f);
        foreach (Sprite frame in frames)
        {
            cabinetImage.sprite = frame;
            yield return new WaitForSeconds(frameTime);
        }

        // 6. Show the book and the notes
        Show(contentGroup);
    }

    private void Show(CanvasGroup group)
    {
        group.alpha = 1f;
        group.blocksRaycasts = true;
    }

    private void Hide(CanvasGroup group)
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }
}
