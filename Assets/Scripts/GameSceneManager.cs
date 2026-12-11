using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.4f;

    private static bool isPausing = false;
    
    public static bool IsPausing { get { return isPausing; } set { isPausing = value; } }
    public static bool IsTransitioning { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // reset on start
        IsTransitioning = false;
        IsPausing = false;
        Time.timeScale = 1f;

        // fade in
        StartCoroutine(Fade(1f, 0f, true));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStartButtonClick()
    {
        StartCoroutine(DelayChangeScene("MainScene", false));
    }

    public void OnResumeButtonClick()
    {
        IsPausing = false;
        Time.timeScale = 1f;
    }

    public void OnBackToMainButtonClick()
    {
        StartCoroutine(DelayChangeScene("MainMenu", false));
    }

    IEnumerator DelayChangeScene(string SceneName, bool hideFade)
    {
        if (IsTransitioning)
            yield break;

        IsTransitioning = true;
        IsPausing = true;
        Time.timeScale = 0f;

        yield return StartCoroutine(Fade(0f, 1f, hideFade));
        SceneManager.LoadScene(SceneName);
    }

    public void OnExitButtonClick()
    {
        Application.Quit();
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, bool hideFade)
    {
        float timer = 0f;

        Color color = fadeImage.color;

        color.a = startAlpha;
        fadeImage.color = color;

        fadeImage.gameObject.SetActive(true);

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            float t = timer / fadeDuration;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);

            fadeImage.color = color;

            yield return null;
        }

        color.a = endAlpha;
        fadeImage.color = color;

        fadeImage.gameObject.SetActive(!hideFade);
    }
}
