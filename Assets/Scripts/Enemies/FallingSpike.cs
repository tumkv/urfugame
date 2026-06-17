using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 8f;
    [SerializeField] private float lifeTime = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.down * fallSpeed;

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (DeathFade.Instance != null)
            {
                DeathFade.Instance.StartDeath();
            }

            return;
        }

        if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}