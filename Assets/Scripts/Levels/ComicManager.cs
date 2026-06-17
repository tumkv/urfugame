using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ComicManager : MonoBehaviour
{
    [System.Serializable]
    public class ComicFrame
    {
        public Sprite image;
        public bool useZoom = true;
    }

    [Header("Кадры комикса")]
    [SerializeField] private ComicFrame[] frames;

    [Header("Интерфейс")]
    [SerializeField] private Image comicImage;
    [SerializeField] private CanvasGroup comicCanvasGroup;
    [SerializeField] private GameObject continueText;

    [Header("Настройки")]
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float zoomDuration = 6f;
    [SerializeField] private float zoomAmount = 1.08f;

    [Header("Следующая сцена")]
    [SerializeField] private string nextSceneName = "_Main";

    private RectTransform comicRectTransform;
    private int currentFrameIndex;
    private bool isSwitching;
    private Coroutine zoomCoroutine;

    private void Awake()
    {
        if (comicImage != null)
        {
            comicRectTransform = comicImage.rectTransform;
        }
    }

    private void Start()
    {
        if (frames == null || frames.Length == 0)
        {
            Debug.LogError("В ComicManager не добавлены кадры комикса.");
            return;
        }

        if (comicImage == null)
        {
            Debug.LogError("В ComicManager не назначен Comic Image.");
            return;
        }

        if (comicCanvasGroup == null)
        {
            Debug.LogError("В ComicManager не назначен Comic Canvas Group.");
            return;
        }

        currentFrameIndex = 0;
        ShowFrameImmediate(currentFrameIndex);
    }

    private void Update()
    {
        if (isSwitching)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            ShowNextFrame();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SkipComic();
        }
    }

    public void ShowNextFrame()
    {
        if (isSwitching)
        {
            return;
        }

        currentFrameIndex++;

        if (currentFrameIndex >= frames.Length)
        {
            FinishComic();
            return;
        }

        StartCoroutine(ChangeFrame(currentFrameIndex));
    }

    private void ShowFrameImmediate(int frameIndex)
    {
        ComicFrame frame = frames[frameIndex];

        comicImage.sprite = frame.image;
        comicCanvasGroup.alpha = 1f;

        StartFrameAnimation(frame);
    }

    private IEnumerator ChangeFrame(int frameIndex)
    {
        isSwitching = true;

        if (continueText != null)
        {
            continueText.SetActive(false);
        }

        yield return FadeCanvas(1f, 0f);

        ComicFrame frame = frames[frameIndex];
        comicImage.sprite = frame.image;

        StartFrameAnimation(frame);

        yield return FadeCanvas(0f, 1f);

        if (continueText != null)
        {
            continueText.SetActive(true);
        }

        isSwitching = false;
    }

    private IEnumerator FadeCanvas(float startAlpha, float endAlpha)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            comicCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsedTime / fadeDuration
            );

            yield return null;
        }

        comicCanvasGroup.alpha = endAlpha;
    }

    private void StartFrameAnimation(ComicFrame frame)
    {
        if (zoomCoroutine != null)
        {
            StopCoroutine(zoomCoroutine);
        }

        comicRectTransform.localScale = Vector3.one;

        if (frame.useZoom)
        {
            zoomCoroutine = StartCoroutine(ZoomFrame());
        }
    }

    private IEnumerator ZoomFrame()
    {
        float elapsedTime = 0f;

        Vector3 startScale = Vector3.one;
        Vector3 endScale = Vector3.one * zoomAmount;

        while (elapsedTime < zoomDuration)
        {
            elapsedTime += Time.deltaTime;

            comicRectTransform.localScale = Vector3.Lerp(
                startScale,
                endScale,
                elapsedTime / zoomDuration
            );

            yield return null;
        }

        comicRectTransform.localScale = endScale;
    }

    public void SkipComic()
    {
        FinishComic();
    }

    private void FinishComic()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}