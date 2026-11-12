using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Tween Params")]
    [SerializeField] private CanvasGroup canvas;
    [SerializeField] private RectTransform rectTransform;
    private float fadeTime = 1.0f;

    public void FadeAndLoad(string sceneName, float duration)
    {
        StartCoroutine(FadeTransition(sceneName, duration));
    }

    IEnumerator FadeTransition(string sceneName, float duration) //Plays a fade in effect and changes the scene
    {
        float time = 0;
        Color color = fadeImage.color;
        while (time < duration)
        {
            time += Time.deltaTime;

            color.a = time / duration;

            fadeImage.color = color;

            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }

    IEnumerator FadeOut() //Plays a fade out effect when the new scene is loaded
    {
        float time = 0;
        Color color = fadeImage.color;
        while (time < 1)
        {
            time += Time.deltaTime;

            color.a = 1f - (time / 1f);

            fadeImage.color = color;

            yield return null;
        }
    }

    public void LoadTitleScreen()
    {
        FadeAndLoad("TitleScreen", 1);
    }

    public void LoadGame()
    {
        FadeAndLoad("Game", 2);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadCredits() //Opens the credits panel with a bounce animation
    {
        canvas.gameObject.SetActive(true);
        canvas.alpha = 0.0f;
        rectTransform.transform.localPosition = new Vector3(0f, -1000f, 0f);
        rectTransform.DOAnchorPos(new Vector2(0f, 0f), fadeTime, false).SetEase(Ease.OutElastic);
        canvas.DOFade(1, fadeTime);
    }

    public void CloseCredits() //Closes the credits panel with a fade efcet
    {
        canvas.alpha = 0.0f;
        rectTransform.transform.localPosition = new Vector3(0f, 0f, 0f);
        rectTransform.DOAnchorPos(new Vector2(0f, -1500f), fadeTime, false).SetEase(Ease.InOutQuint);
        canvas.DOFade(1, fadeTime);
    }

    public void LoadLevelSelect()
    {
        levelSelectPanel.transform.DOMove(new Vector2(960, 540), 1);
    }

    public void LevelSelectBack()
    {
        levelSelectPanel.transform.DOMove(new Vector2(960, 2000), 1);
    }

    private void Start()
    {
        StartCoroutine(FadeOut());
    }
}
