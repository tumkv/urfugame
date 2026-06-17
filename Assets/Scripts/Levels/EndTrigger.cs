using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndTrigger : MonoBehaviour
{
    [Header("Затемнение")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Конец игры")]
    [SerializeField] private float waitBeforeMenu = 2f;
    [SerializeField] private string mainMenuSceneName = "_Main";

    [Header("Необязательно")]
    [SerializeField] private GameObject endText;

    private bool isEnding;

    private void Start()
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.interactable = false;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        if (endText != null)
        {
            endText.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isEnding || !collision.CompareTag("Player"))
        {
            return;
        }

        isEnding = true;

        StopPlayer(collision);

        StartCoroutine(EndSequence());
    }

    private void StopPlayer(Collider2D playerCollider)
    {
        PlayerMovement playerMovement =
            playerCollider.GetComponentInParent<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        Rigidbody2D playerRigidbody =
            playerCollider.GetComponentInParent<Rigidbody2D>();

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
        }
    }

    private IEnumerator EndSequence()
    {
        if (fadeCanvasGroup == null)
        {
            Debug.LogError("В EndTrigger не назначен Fade Canvas Group.");
            yield break;
        }

        fadeCanvasGroup.blocksRaycasts = true;

        float elapsedTime = 0f;
        float startAlpha = fadeCanvasGroup.alpha;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            fadeCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                1f,
                elapsedTime / fadeDuration
            );

            yield return null;
        }

        fadeCanvasGroup.alpha = 1f;

        if (endText != null)
        {
            endText.SetActive(true);
        }

        yield return new WaitForSeconds(waitBeforeMenu);

        SceneManager.LoadScene(mainMenuSceneName);
    }
}