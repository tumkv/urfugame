using UnityEngine;

public class Respawnable : MonoBehaviour
{
    private Vector3 respawnPosition;
    private Rigidbody2D rb;

    private void Start()
    {
        respawnPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();

    }

    public void Respawn()
    {

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        transform.position = respawnPosition;
    }
}