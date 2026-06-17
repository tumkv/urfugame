using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSounds : MonoBehaviour
{
    [Header("Движение слизня")]
    [SerializeField] private AudioClip[] slimeMoveSounds;

    [Header("Прыжки")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip[] wallJumpSounds;

    [Header("Приземление")]
    [SerializeField] private AudioClip landSound;

    [Header("Другие звуки")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;

    [Header("Громкость")]
    [SerializeField, Range(0f, 1f)] private float moveVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float jumpVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float wallJumpVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float landVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySlimeMove()
    {
        PlayRandomClip(slimeMoveSounds, moveVolume);
    }

    public void PlayJump()
    {
        PlayClip(jumpSound, jumpVolume);
    }

    public void PlayWallJump()
    {
        // Если отдельные звуки воллджампа не назначены,
        // будет использован обычный звук прыжка
        if (wallJumpSounds != null && wallJumpSounds.Length > 0)
        {
            PlayRandomClip(wallJumpSounds, wallJumpVolume);
        }
        else
        {
            PlayJump();
        }
    }

    public void PlayLand()
    {
       PlayClip(landSound, landVolume);
    }

    public void PlayHit()
    {
        PlayClip(hitSound, hitVolume);
    }

    public void PlayDeath()
    {
        PlayClip(deathSound, deathVolume);
    }

    private void PlayRandomClip(AudioClip[] clips, float volume)
    {
        if (clips == null || clips.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, clips.Length);
        PlayClip(clips[randomIndex], volume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}