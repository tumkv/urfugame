using UnityEngine;
using System;

[RequireComponent(typeof(AudioSource))]
public class PressurePlate : MonoBehaviour
{
    public bool isPressed = false;

    public Action OnPressed;
    public Action OnReleased;

    public float pressDepth = 0.1f;
    public float pressSpeed = 8f;

    [Header("Звук нажатия")]
    [SerializeField] private AudioClip pressSound;
    [SerializeField, Range(0f, 1f)] private float pressVolume = 0.8f;

    private int objectsOnPlate = 0;

    private float releaseDelay = 0.1f;
    private float releaseTimer = 0f;

    private Vector3 startPosition;
    private Vector3 pressedPosition;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        startPosition = transform.position;
        pressedPosition = startPosition + Vector3.down * pressDepth;
    }

    private void Update()
    {
        if (objectsOnPlate > 0)
        {
            releaseTimer = releaseDelay;
            SetPressed(true);
        }
        else
        {
            releaseTimer -= Time.deltaTime;

            if (releaseTimer <= 0f)
            {
                SetPressed(false);
            }
        }

        if (isPressed)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                pressedPosition,
                Time.deltaTime * pressSpeed
            );
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                startPosition,
                Time.deltaTime * pressSpeed
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Box") ||
            collision.CompareTag("Player"))
        {
            objectsOnPlate++;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Box") ||
            collision.CompareTag("Player"))
        {
            objectsOnPlate--;

            if (objectsOnPlate < 0)
            {
                objectsOnPlate = 0;
            }
        }
    }

    private void SetPressed(bool pressed)
    {
        if (isPressed == pressed)
        {
            return;
        }

        isPressed = pressed;

        if (isPressed)
        {
            PlayPressSound();
            OnPressed?.Invoke();
        }
        else
        {
            OnReleased?.Invoke();
        }
    }

    private void PlayPressSound()
    {
        if (pressSound != null)
        {
            audioSource.PlayOneShot(
                pressSound,
                pressVolume
            );
        }
    }
}