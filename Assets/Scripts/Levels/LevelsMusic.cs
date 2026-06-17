using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class LevelMusic : MonoBehaviour
{
    public static LevelMusic Instance { get; private set; }

    [Header("Музыка уровней")]
    [SerializeField] private AudioClip levelMusic;

    [Header("Настройки")]
    [SerializeField, Range(0f, 1f)]
    private float volume = 0.4f;

    private AudioSource audioSource;

    private void Awake()
    {
        // Не создаём второй экземпляр музыки
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.volume = volume;

        if (levelMusic != null)
        {
            audioSource.clip = levelMusic;
            audioSource.Play();
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode loadSceneMode
    )
    {
        // На главном меню и в комиксе музыка уровней не нужна
        if (scene.name == "_Main" ||
            scene.name == "IntroComic")
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void PauseMusic()
    {
        if (audioSource != null)
        {
            audioSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (audioSource != null)
        {
            audioSource.UnPause();
        }
    }

    public void StopMusic()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}