using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Collider2D))]
public class DoorTeleport : MonoBehaviour
{
    [Header("Телепортация")]
    [SerializeField] private Transform exitPoint;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float waitAfterTeleport = 0.2f;
    [SerializeField] private float interactDistance = 1.2f;

    [Header("Звук двери")]
    [SerializeField] private AudioClip teleportSound;

    [SerializeField, Range(0f, 1f)]
    private float teleportVolume = 0.8f;

    private bool playerInside;
    private bool isTeleporting;

    private Transform player;
    private Collider2D doorCollider;
    private AudioSource audioSource;

    private void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (!playerInside || isTeleporting || player == null)
        {
            return;
        }

        Vector2 closestPoint =
            doorCollider.ClosestPoint(player.position);

        float distance = Vector2.Distance(
            player.position,
            closestPoint
        );

        if (distance > interactDistance)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            StartCoroutine(TeleportSequence());
        }
    }

    private IEnumerator TeleportSequence()
    {
        if (player == null || exitPoint == null)
        {
            yield break;
        }

        isTeleporting = true;

        PlayTeleportSound();

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        SpriteRenderer[] sprites =
            player.GetComponentsInChildren<SpriteRenderer>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        yield return StartCoroutine(
            Fade(sprites, 1f, 0f)
        );

        player.position = exitPoint.position;

        yield return new WaitForSeconds(waitAfterTeleport);

        yield return StartCoroutine(
            Fade(sprites, 0f, 1f)
        );

        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
        }

        isTeleporting = false;
    }

    private void PlayTeleportSound()
    {
        if (teleportSound != null)
        {
            audioSource.PlayOneShot(
                teleportSound,
                teleportVolume
            );
        }
    }

    private IEnumerator Fade(
        SpriteRenderer[] sprites,
        float startAlpha,
        float endAlpha
    )
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            float alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                time / fadeDuration
            );

            foreach (SpriteRenderer sprite in sprites)
            {
                Color color = sprite.color;

                sprite.color = new Color(
                    color.r,
                    color.g,
                    color.b,
                    alpha
                );
            }

            time += Time.deltaTime;
            yield return null;
        }

        foreach (SpriteRenderer sprite in sprites)
        {
            Color color = sprite.color;

            sprite.color = new Color(
                color.r,
                color.g,
                color.b,
                endAlpha
            );
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        playerInside = true;
        player = collision.transform;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        if (isTeleporting)
        {
            return;
        }

        playerInside = false;
        player = null;
    }
}