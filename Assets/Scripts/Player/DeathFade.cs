using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathFade : MonoBehaviour
{
    public static DeathFade Instance;

    [Header("Затемнение")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeOutDuration = 0.7f;
    [SerializeField] private float fadeInDuration = 0.7f;
    [SerializeField] private float reloadDelay = 0.2f;

    private bool isDying;

    private void Awake()
    {
        Instance = this;

        // При запуске экран полностью чёрный
        fadeCanvasGroup.alpha = 1f;
        fadeCanvasGroup.blocksRaycasts = true;
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    // Плавное появление сцены
    private IEnumerator FadeIn()
    {
        float timer = 0f;

        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;

            fadeCanvasGroup.alpha =
                1f - Mathf.Clamp01(timer / fadeInDuration);

            yield return null;
        }

        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
    }

    public void StartDeath()
    {
        if (isDying)
            return;

        StartCoroutine(DeathRoutine());
    }

    // Затемнение при смерти
    private IEnumerator DeathRoutine()
    {
        isDying = true;

        Time.timeScale = 0f;

        fadeCanvasGroup.blocksRaycasts = true;

        float startAlpha = fadeCanvasGroup.alpha;
        float timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;

            fadeCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                1f,
                timer / fadeOutDuration
            );

            yield return null;
        }

        fadeCanvasGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(reloadDelay);

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}