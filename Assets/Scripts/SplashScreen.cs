using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private Image fadeImage;
    [SerializeField] private float loadingTime = 1.8f;

    private IEnumerator Start()
    {
        // 1. The logo grows and fades in
        logoGroup.alpha = 0f;
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.DOFade(1f, 0.6f);
        logo.DOScale(1f, 0.6f).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(0.6f);

        // 2. The loading bar fills
        loadingBarFill.fillAmount = 0f;
        loadingBarFill.DOFillAmount(1f, loadingTime);
        yield return new WaitForSeconds(loadingTime);

        // 3. The bar and the logo punch
        loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.35f);
        logo.DOPunchScale(Vector3.one * 0.12f, 0.35f);
        yield return new WaitForSeconds(0.5f);

        // 4. The screen fades to black, then the menu opens
        fadeImage.DOFade(1f, 0.5f);
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("MainMenu");
    }
}
