using System.Collections;
using UnityEngine;

public class SpikeBossFight : MonoBehaviour
{
    [SerializeField] private GameObject spikePrefab;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private float spawnWidth = 8f;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float fightDuration = 20f;

    [SerializeField] private GameObject exitDoor;

    private bool fightStarted;

    public void StartFight()
    {
        if (fightStarted)
            return;

        fightStarted = true;
        StartCoroutine(FightCoroutine());
    }

    private IEnumerator FightCoroutine()
    {
        float timer = 0f;

        while (timer < fightDuration)
        {
            SpawnSpike();

            yield return new WaitForSeconds(spawnInterval);

            timer += spawnInterval;
        }

        OpenExitDoor();
    }

    private void SpawnSpike()
    {
        if (spikePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("Не назначен spikePrefab или spawnPoint");
            return;
        }

        float randomX = Random.Range(-spawnWidth / 2f, spawnWidth / 2f);

        Vector3 spawnPosition = spawnPoint.position + new Vector3(randomX, 0f, 0f);

        Instantiate(spikePrefab, spawnPosition, Quaternion.Euler(0f, 0f, 180f));
    }

    private void OpenExitDoor()
    {
        if (exitDoor != null)
        {
            exitDoor.SetActive(false);
        }
    }
}