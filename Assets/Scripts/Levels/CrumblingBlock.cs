using System.Collections;
using UnityEngine;

public class CrumblingBlock : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float crumbleDelay = 0.7f;
    [SerializeField] private float respawnDelay = 3f;

    [Header("Тряска")]
    [SerializeField] private float shakeStrength = 0.05f;

    private Rigidbody2D rb;
    private Collider2D blockCollider;
    private SpriteRenderer spriteRenderer;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool isCrumbling;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        blockCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = transform.position;
        startRotation = transform.rotation;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isCrumbling)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Crumble());
        }
    }

    private IEnumerator Crumble()
    {
        isCrumbling = true;

        float timer = 0f;

        // Блок трясётся перед падением
        while (timer < crumbleDelay)
        {
            timer += Time.deltaTime;

            float offsetX = Random.Range(-shakeStrength, shakeStrength);
            float offsetY = Random.Range(-shakeStrength, shakeStrength);

            transform.position = startPosition + new Vector3(offsetX, offsetY, 0f);

            yield return null;
        }

        transform.position = startPosition;

        // Блок временно исчезает
        spriteRenderer.enabled = false;
        blockCollider.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        yield return new WaitForSeconds(respawnDelay);

        // Возвращение блока
        transform.position = startPosition;
        transform.rotation = startRotation;

        spriteRenderer.enabled = true;
        blockCollider.enabled = true;

        isCrumbling = false;
    }
}