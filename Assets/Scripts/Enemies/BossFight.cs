using UnityEngine;

public class BossFightStarter : MonoBehaviour
{
    [SerializeField] private PressurePlate pressurePlate;
    [SerializeField] private SpikeBossFight bossFight;

    private void Start()
    {
        pressurePlate.OnPressed += StartBossFight;
    }

    private void OnDestroy()
    {
        pressurePlate.OnPressed -= StartBossFight;
    }

    private void StartBossFight()
    {
        bossFight.StartFight();
    }
}