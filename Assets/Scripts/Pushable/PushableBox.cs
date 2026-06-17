using UnityEngine;

public class PushableBox2D : MonoBehaviour
{
    public float pushForce = 8f;
    public float maxSpeed = 2f;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Vector2 pushDirection = transform.position - collision.transform.position;
        pushDirection.y = 0;
        pushDirection.Normalize();

        rb.AddForce(pushDirection * pushForce, ForceMode2D.Force);

        rb.linearVelocity = new Vector2(
            Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed),
            rb.linearVelocity.y
        );
    }
}