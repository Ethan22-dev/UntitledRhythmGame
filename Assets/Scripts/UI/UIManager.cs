using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    private bool comboGuideOpen = false;
    private bool pauseMenuOpen = false;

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
    [SerializeField] private RectTransform weaponGuide;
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

    public void LoadGame() //Loads hallway scene
    {
        FadeAndLoad("Hallway", 2);
    }

    public void LoadMusicRoom() //Loads music room scene
    {
        FadeAndLoad("Game", 2);
    }

    public void QuitGame() //Closes game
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
        rectTransform.DOAnchorPos(new Vector2(0f, -1500f), fadeTime, false).SetEase(Ease.InOutElastic);
        canvas.DOFade(1, fadeTime);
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
        if (Input.GetKeyDown(pauseKey) && !gamePaused && !comboGuideOpen)
        {
            gamePaused = true;
            pauseMenuOpen = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;   
            pauseMenu.transform.DOMove(new Vector2(960, 540), 1).SetUpdate(true);
        }
        else if (Input.GetKeyDown(pauseKey) && gamePaused && !comboGuideOpen)
        {
            gamePaused = false;
            pauseMenuOpen = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            pauseMenu.transform.DOMove(new Vector2(960, -750), 1).SetUpdate(true);
        }
    }

    IEnumerator LoadComboGuides() //Opens combo guide menu with a slide animation
    {
        gamePaused = true;
        comboGuideOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;

        comboGuideButtons[0].transform.DOMove(new Vector2(480, 1080), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);

        yield return new WaitForSecondsRealtime(0.1f);

        comboGuideButtons[1].transform.DOMove(new Vector2(480, 540), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);

        yield return new WaitForSecondsRealtime(0.1f);

        comboGuideButtons[2].transform.DOMove(new Vector2(480, 0), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);
    }

    IEnumerator CloseComboGuides() //Opens combo guide menu with a slide animation
    {
        gamePaused = false;
        comboGuideOpen = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;

        comboGuideButtons[0].transform.DOMove(new Vector2(-480, 1080), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);

        yield return new WaitForSecondsRealtime(0.1f);

        comboGuideButtons[1].transform.DOMove(new Vector2(-480, 540), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);

        yield return new WaitForSecondsRealtime(0.1f);

        comboGuideButtons[2].transform.DOMove(new Vector2(-480, 0), 1, false).SetEase(Ease.InOutCirc).SetUpdate(true);
    }

    public void LoadWeaponGuide() //Opens weapon guide menu with a slide animation
    {
        weaponGuide.DOMove(new Vector2(1920, 540), 1, false).SetEase(Ease.InSine).SetUpdate(true);
    }

    public void CloseWeaponGuide() //Closes weapon guide menu with a slide animation
    {
        weaponGuide.DOMove(new Vector2(1920, 1620), 1, false).SetEase(Ease.OutSine).SetUpdate(true);
    }

    private void Start()
    {
        StartCoroutine(FadeOut());
    }

    private void Update()
    {
        PauseGame();

        if (Input.GetKeyDown(comboGuideKey) && !gamePaused && !pauseMenuOpen)
        {
            StartCoroutine(LoadComboGuides());
        }
        else if (Input.GetKeyDown(comboGuideKey) && gamePaused && !pauseMenuOpen)
        {
            StartCoroutine(CloseComboGuides());
            CloseWeaponGuide();
        }
    }
}
