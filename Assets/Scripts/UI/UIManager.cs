using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    [Header("Variables")]
    public bool gamePaused = false;
    private float fadeTime = 1.0f;
    private KeyCode pauseKey = KeyCode.Escape;
    private KeyCode comboGuideKey = KeyCode.M;

    [Header("Images")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private RectTransform levelSelectPanel;
    [SerializeField] private RectTransform pauseMenu;
    [SerializeField] private RectTransform infoPanel;
    [SerializeField] private RectTransform[] comboGuideButtons;

    [Header("Tween Params")]
    [SerializeField] private CanvasGroup canvas;
    [SerializeField] private RectTransform rectTransform;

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
            time += Time.unscaledDeltaTime;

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
            time += Time.unscaledDeltaTime;

            color.a = 1f - (time / 1f);

            fadeImage.color = color;

            yield return null;
        }
    }

    public void LoadTitleScreen() //Loads title screen
    {
        FadeAndLoad("TitleScreen", 2);
        gamePaused = false;
        Time.timeScale = 1f;
    }

    public void LoadGame() //Loads main scene
    {
        FadeAndLoad("Game", 2);
    }

    public void QuitGame() //Closes game
    {
        Application.Quit();
    }

    public void LoadLevelSelect() //Opens the level select panel with a slide animation
    {
        levelSelectPanel.transform.DOMove(new Vector2(960, 540), 1).SetEase(Ease.InOutCirc);
    }

    public void CloseLevelSelect() //Closes the level select panel with a slide animation
    {
        levelSelectPanel.transform.DOMove(new Vector2(960, 1750), 1).SetEase(Ease.InOutCirc);
    }

    public void LoadInfoPanel() //Opens the info panel with a slide animation
    {
        infoPanel.transform.DOMove(new Vector2(960, 540), 0.75f).SetEase(Ease.InSine);
    }

    public void CloseInfoPanel() //Closes the info panel with a slide animation
    {
        infoPanel.transform.DOMove(new Vector2(960, -1000), 0.75f).SetEase(Ease.InSine);
    }

    public void PauseGame() //Opens and closes the pause menu with a slide animation
    {
        if (Input.GetKeyDown(pauseKey) && !gamePaused)
        {
            gamePaused = true;
            Time.timeScale = 0f;
            pauseMenu.transform.DOMove(new Vector2(960, 540), 1).SetUpdate(true);
            Debug.Log("Paused");
        }
        else if (Input.GetKeyDown(pauseKey) && gamePaused)
        {
            gamePaused = false;
            Time.timeScale = 1f;
            pauseMenu.transform.DOMove(new Vector2(960, -750), 1).SetUpdate(true);
            Debug.Log("Unpaused");
        }
    }

    IEnumerator LoadComboGuides() //Opens combo guide menu with a slide animation
    {
        comboGuideButtons[0].transform.DOMove(new Vector2(960, 1080), 1, false).SetEase(Ease.InOutCirc);

        yield return new WaitForSeconds(0.1f);

        comboGuideButtons[1].transform.DOMove(new Vector2(960, 540), 1, false).SetEase(Ease.InOutCirc);

        yield return new WaitForSeconds(0.1f);

        comboGuideButtons[2].transform.DOMove(new Vector2(960, 0), 1, false).SetEase(Ease.InOutCirc);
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
        rectTransform.DOAnchorPos(new Vector2(0f, -1500f), fadeTime, false).SetEase(Ease.InOutElastic);
        canvas.DOFade(1, fadeTime);
    }

    /*private void Awake() //Prevents more than one instance of this object
    {
        if (instance != null)
        {
            if (this != instance)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }*/

    private void Start()
    {
        StartCoroutine(FadeOut());
    }

    private void Update()
    {
        PauseGame();

        if (Input.GetKeyDown(comboGuideKey) && !gamePaused)
        {
            StartCoroutine(LoadComboGuides());
        }
    }
}
