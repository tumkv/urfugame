using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUnlocker : MonoBehaviour
{
    [Header("Анимация портала")]
    [SerializeField] private Sprite[] portalFrames;
    [SerializeField] private float frameRate = 0.2f;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;
    private float frameTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        AnimatePortal();
    }

    private void AnimatePortal()
    {
        if (portalFrames == null || portalFrames.Length == 0)
            return;

        frameTimer += Time.deltaTime;

        if (frameTimer >= frameRate)
        {
            frameTimer = 0f;

            currentFrame++;

            if (currentFrame >= portalFrames.Length)
                currentFrame = 0;

            spriteRenderer.sprite = portalFrames[currentFrame];
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            UnlockAndLoadNextLevel();
        }
    }

    private void UnlockAndLoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if (nextScene > PlayerPrefs.GetInt("Scenes", 1))
        {
            PlayerPrefs.SetInt("Scenes", nextScene);
            PlayerPrefs.Save();
        }

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("Следующего уровня нет в Build Settings");
        }
    }
}