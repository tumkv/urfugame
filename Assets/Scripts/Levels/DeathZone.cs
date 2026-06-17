using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Игрок → затемнение и рестарт
        if (collision.CompareTag("Player"))
        {
            if (DeathFade.Instance != null)
            {
                DeathFade.Instance.StartDeath();
            }

            return;
        }

        // Коробка → респавн
        if (collision.CompareTag("Box"))
        {
            Respawnable respawn = collision.GetComponent<Respawnable>();

            if (respawn != null)
            {
                respawn.Respawn();
            }
        }
    }
}