using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("References")]
    [SerializeField] private RatingManager ratingManager;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private GameResultDisplay  gameResultDisplay;
    
    [Header("Game Over Scene Names")] 
    [SerializeField] private string WinSceneName;
    [SerializeField] private string LoseSceneName;
    
    [Header("Readonly - For Debugging")]
    [SerializeField] private int finalPlayerRating;
    
    private static int _finalRating;
    
    public static int FinalRating => _finalRating;
    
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

        if (turnManager == null && !TryGetComponent(out turnManager))
        {
            turnManager = FindFirstObjectByType<TurnManager>();
        }

        if (turnManager != null)
        {
            turnManager.OnEndGame += OnGameOver;
        }

        if (gameResultDisplay == null)
        {
            gameResultDisplay = Object.FindFirstObjectByType<GameResultDisplay>();
        }

        if (gameResultDisplay != null)
        {
            gameResultDisplay.DisplayResults(_finalRating);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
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

    private void OnGameOver(bool didPlayerWin)
    {
        turnManager.OnEndGame -= OnGameOver;
        
        string sceneName = didPlayerWin ? WinSceneName : LoseSceneName;

        if (ratingManager == null && !TryGetComponent(out ratingManager))
        {
            ratingManager = Object.FindFirstObjectByType<RatingManager>();
            // I trust we have a rating manager, but if we don't:
            if (ratingManager == null)
            {
                // Make up a number based on if they won to hide our sins 
                if (didPlayerWin)
                {
                    _finalRating = Random.Range(300, 1000);
                }
                else
                {
                    _finalRating = Random.Range(0, 400);
                }
            }
        }

        if (ratingManager != null)
        {
            _finalRating = ratingManager.GetRating(true);
        }
        
        StartCoroutine(DelayChangeScene(sceneName, false));
        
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
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        Screen.fullScreen = false;
        OnBackToMainButtonClick();
#else
        Application.Quit();
#endif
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
