using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ElevatorPlatform : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float speed = 2f;

    [Header("Звук запуска лифта")]
    [SerializeField] private AudioClip movementSound;
    [SerializeField, Range(0f, 1f)] private float movementVolume = 0.6f;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    private bool isMoving = false;
    private bool isStopped = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void FixedUpdate()
    {
        if (isMoving && !isStopped)
        {
            Vector2 newPosition =
                rb.position +
                Vector2.up * speed * Time.fixedDeltaTime;

            rb.MovePosition(newPosition);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isStopped)
        {
            return;
        }

        if (collision.collider.CompareTag("Player"))
        {
            if (!isMoving)
            {
                isMoving = true;
                PlayMovementSound();
            }

            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ElevatorStop"))
        {
            isMoving = false;
            isStopped = true;
        }
    }

    private void PlayMovementSound()
    {
        if (movementSound != null)
        {
            audioSource.PlayOneShot(
                movementSound,
                movementVolume
            );
        }
    }
}