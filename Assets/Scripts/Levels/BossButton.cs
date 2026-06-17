using UnityEngine;

public class BossButton : MonoBehaviour
{
    [SerializeField] private SpikeBossFight bossFight;

    private bool isPressed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isPressed)
            return;

        if (collision.CompareTag("Player"))
        {
            isPressed = true;
            bossFight.StartFight();
        }
    }
}