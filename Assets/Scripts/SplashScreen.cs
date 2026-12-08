using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private float loadingTime = 1.8f;

    private IEnumerator Start()
    {
        loadingBarFill.fillAmount = 0f;
        loadingBarFill.DOFillAmount(1f, loadingTime);
        yield return new WaitForSeconds(loadingTime);

        loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.35f);
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("MainMenu");
    }
}
