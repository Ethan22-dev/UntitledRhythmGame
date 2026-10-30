using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;

    public void FadeAndLoad(string sceneName, float duration)
    {
        StartCoroutine(FadeTransition(sceneName, duration));
    }

    //Plays a fade in effect and changes the scene
    IEnumerator FadeTransition(string sceneName, float duration)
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

    //Plays a fade out effect when the new scene is loaded
    IEnumerator FadeOut()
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

    private void Start()
    {
        StartCoroutine(FadeOut());
    }
}
