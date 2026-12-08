using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

// Waits for the button punch, then opens a scene.
public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        StartCoroutine(WaitAndLoad(sceneName));
    }

    private IEnumerator WaitAndLoad(string sceneName)
    {
        yield return new WaitForSeconds(0.35f);
        DOTween.KillAll();
        SceneManager.LoadScene(sceneName);
    }
}
