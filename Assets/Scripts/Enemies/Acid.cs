using UnityEngine;
using UnityEngine.SceneManagement;

public class Acid : MonoBehaviour
{
    [Header("Анимация кислоты")]
    [SerializeField] private Sprite[] acidFrames;
    [SerializeField] private float frameRate = 0.2f;

    [Header("Физика коробки")]
    [SerializeField] private float submergeDepth = 0.15f;
    [SerializeField] private float springStrength = 80f;
    [SerializeField] private float damping = 12f;
    [SerializeField] private float pushForce = 15f;
    [SerializeField] private float maxHorizontalSpeed = 3f;

    private Collider2D acidCollider;
    private SpriteRenderer spriteRenderer;

    private int currentFrame;
    private float frameTimer;

    private void Awake()
    {
        acidCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        AnimateAcid();
    }

    private void AnimateAcid()
    {
        if (acidFrames == null || acidFrames.Length == 0)
            return;

        frameTimer += Time.deltaTime;

        if (frameTimer >= frameRate)
        {
            frameTimer = 0f;

            currentFrame++;

            if (currentFrame >= acidFrames.Length)
                currentFrame = 0;

            spriteRenderer.sprite = acidFrames[currentFrame];
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Die();
            return;
        }

        if (!collision.CompareTag("Box"))
            return;

        Rigidbody2D rb = collision.attachedRigidbody;

        if (rb == null)
            return;

        float acidSurfaceY = acidCollider.bounds.max.y;
        float targetBottomY = acidSurfaceY - submergeDepth;

        float boxBottomY = collision.bounds.min.y;
        float depth = targetBottomY - boxBottomY;

        if (depth <= 0f)
            return;

        float upwardForce = depth * springStrength - rb.linearVelocity.y * damping;

        rb.AddForce(Vector2.up * upwardForce, ForceMode2D.Force);

        if (rb.linearVelocity.x < maxHorizontalSpeed)
        {
            rb.AddForce(Vector2.right * pushForce, ForceMode2D.Force);
        }
    }

    private void Die()
    {
        DeathFade.Instance.StartDeath();
    }
}