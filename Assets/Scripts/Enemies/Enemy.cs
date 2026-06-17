using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 2f;

    [SerializeField] private float startMovementTime = 2f;
    private float movementTime;

    [Header("Анимация")]
    [SerializeField] private Animator animator;

    private void Start()
    {
        movementTime = startMovementTime / 2f;
    }

    private void FixedUpdate()
    {
        if (movementTime > 0f)
        {
            movementTime -= Time.fixedDeltaTime;
        }
        else
        {
            movementSpeed = -movementSpeed;
            movementTime = startMovementTime;
        }

        Vector2 movementVec = Vector2.right;

        transform.Translate(
            movementVec * movementSpeed * Time.fixedDeltaTime,
            Space.World
        );

        animator.SetBool("isWalking", Mathf.Abs(movementSpeed) > 0.01f);
    }
}