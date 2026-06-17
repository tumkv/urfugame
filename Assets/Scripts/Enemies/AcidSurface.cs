using UnityEngine;

public class AcidWave : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float height = 0.05f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * height;

        transform.localPosition = startPosition + new Vector3(0f, y, 0f);
    }
}