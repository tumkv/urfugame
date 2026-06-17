using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class KeyManager : MonoBehaviour
{
    public static KeyManager Instance;

    [Header("Ключи")]
    [SerializeField] private int keysNeeded = 3;

    [Header("Дверь")]
    [SerializeField] private GameObject door;

    [Header("Звук открытия")]
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField, Range(0f, 1f)] private float doorOpenVolume = 0.8f;

    private int collectedKeys;
    private bool doorOpened;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;

        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void AddKey()
    {
        if (doorOpened)
        {
            return;
        }

        collectedKeys++;

        if (collectedKeys >= keysNeeded)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        if (doorOpened)
        {
            return;
        }

        doorOpened = true;

        if (doorOpenSound != null)
        {
            audioSource.PlayOneShot(
                doorOpenSound,
                doorOpenVolume
            );
        }

        if (door != null)
        {
            door.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Дверь не назначена в KeyManager.");
        }
    }
}