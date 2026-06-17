using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float movementSpeed = 2f;

    [Header("Анимация")]
    [SerializeField] private Animator animator;

    [Header("Источники звука")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectsSource;

    [Header("Музыка босс-файта")]
    [SerializeField] private AudioClip bossFightMusic;

    [Header("Звуки ходьбы")]
    [SerializeField] private AudioClip[] walkingSounds;
    [SerializeField] private float walkingSoundInterval = 0.4f;

    [Header("Звуки рычания")]
    [SerializeField] private AudioClip[] growlSounds;
    [SerializeField] private float minimumGrowlInterval = 3f;
    [SerializeField] private float maximumGrowlInterval = 7f;

    [Header("Громкость")]
    [SerializeField, Range(0f, 1f)]
    private float musicVolume = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float walkingVolume = 0.6f;

    [SerializeField, Range(0f, 1f)]
    private float growlVolume = 0.9f;

    private Transform player;

    private bool isAwake;
    private bool isDead;

    private float walkingSoundTimer;
    private float growlTimer;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        isAwake = false;
        isDead = false;

        walkingSoundTimer = 0f;
        ResetGrowlTimer();

        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
        }

        if (effectsSource != null)
        {
            effectsSource.playOnAwake = false;
            effectsSource.loop = false;
        }

        if (animator != null)
        {
            animator.SetBool("isSleeping", true);
            animator.SetBool("isRunning", false);
        }
    }

    private void Update()
    {
        if (!isAwake || isDead || player == null)
        {
            return;
        }

        ChasePlayer();
        UpdateWalkingSound();
        UpdateGrowlSound();
    }

    private void ChasePlayer()
    {
        float direction = Mathf.Sign(
            player.position.x - transform.position.x
        );

        transform.Translate(
            Vector2.right *
            direction *
            movementSpeed *
            Time.deltaTime,
            Space.World
        );

        Flip(direction);
    }

    private void UpdateWalkingSound()
    {
        walkingSoundTimer -= Time.deltaTime;

        if (walkingSoundTimer > 0f)
        {
            return;
        }

        PlayRandomSound(
            walkingSounds,
            walkingVolume
        );

        walkingSoundTimer = walkingSoundInterval;
    }

    private void UpdateGrowlSound()
    {
        growlTimer -= Time.deltaTime;

        if (growlTimer > 0f)
        {
            return;
        }

        PlayRandomSound(
            growlSounds,
            growlVolume
        );

        ResetGrowlTimer();
    }

    private void ResetGrowlTimer()
    {
        growlTimer = Random.Range(
            minimumGrowlInterval,
            maximumGrowlInterval
        );
    }

    private void PlayRandomSound(
        AudioClip[] sounds,
        float volume
    )
    {
        if (effectsSource == null ||
            sounds == null ||
            sounds.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, sounds.Length);
        AudioClip selectedSound = sounds[randomIndex];

        if (selectedSound != null)
        {
            effectsSource.PlayOneShot(
                selectedSound,
                volume
            );
        }
    }

    private void Flip(float direction)
    {
        if (direction == 0f)
        {
            return;
        }

        Vector3 scale = transform.localScale;

        scale.x = Mathf.Abs(scale.x) * direction;

        transform.localScale = scale;
    }

    public void WakeUp()
    {
        if (isAwake)
        {
            return;
        }

        if (LevelMusic.Instance != null)
        {
            LevelMusic.Instance.PauseMusic();
        }

        isAwake = true;

        walkingSoundTimer = 0f;
        ResetGrowlTimer();

        StartBossFightMusic();

        // Первое рычание сразу после пробуждения
        PlayRandomSound(
            growlSounds,
            growlVolume
        );

        if (animator != null)
        {
            animator.SetBool("isSleeping", false);
            animator.SetBool("isRunning", true);
        }
    }

    private void StartBossFightMusic()
    {
        if (musicSource == null ||
            bossFightMusic == null)
        {
            return;
        }

        musicSource.clip = bossFightMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopBossFightMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void DefeatBoss()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        isAwake = false;

        StopBossFightMusic();

        if (animator != null)
        {
            animator.SetBool("isRunning", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isAwake ||
            isDead ||
            !collision.CompareTag("Player"))
        {
            return;
        }

        DeathFade.Instance.StartDeath();
    }
}