using UnityEngine;

public class BossWakeTrigger : MonoBehaviour
{
    [SerializeField] private Boss boss;

    private bool isActivated;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActivated)
            return;

        if (collision.CompareTag("Player"))
        {
            isActivated = true;

            boss.WakeUp();

            gameObject.SetActive(false);
        }
    }
}