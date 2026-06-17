using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Key : MonoBehaviour
{
    [Header("Внешний вид")]
    [SerializeField] private Sprite greenLeverSprite;

    [Header("Звук активации")]
    [SerializeField] private AudioClip activationSound;

    [SerializeField, Range(0f, 1f)]
    private float activationVolume = 0.8f;

    private SpriteRenderer spriteRenderer;
    private Collider2D triggerCollider;
    private AudioSource audioSource;

    private bool isActivated;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        triggerCollider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated || !collision.CompareTag("Player"))
        {
            return;
        }

        isActivated = true;

        if (activationSound != null)
        {
            audioSource.PlayOneShot(
                activationSound,
                activationVolume
            );
        }

        if (KeyManager.Instance != null)
        {
            KeyManager.Instance.AddKey();
        }
        else
        {
            Debug.LogWarning("В сцене не найден KeyManager.");
        }

        if (spriteRenderer != null && greenLeverSprite != null)
        {
            spriteRenderer.sprite = greenLeverSprite;
        }

        if (triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }
    }
}