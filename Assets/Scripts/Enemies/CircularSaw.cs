using UnityEngine;

public class SawPatrol : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 500f;
    [SerializeField] private float reachDistance = 0.05f;

    private int currentPointIndex;

    private void Update()
    {
        if (points == null || points.Length == 0)
            return;

        Transform targetPoint = points[currentPointIndex];

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPoint.position,
            moveSpeed * Time.deltaTime
        );

        transform.Rotate(
            0f,
            0f,
            -rotateSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            transform.position,
            targetPoint.position
        );

        if (distance <= reachDistance)
        {
            currentPointIndex++;

            if (currentPointIndex >= points.Length)
            {
                currentPointIndex = 0;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (DeathFade.Instance != null)
            {
                DeathFade.Instance.StartDeath();
            }
        }
    }
}