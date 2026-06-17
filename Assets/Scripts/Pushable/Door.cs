using UnityEngine;

public class Door : MonoBehaviour
{
    public PressurePlate plate;
    public GameObject doorObject;

    private void Start()
    {
        doorObject.SetActive(true);

        plate.OnPressed += HideDoor;
        plate.OnReleased += ShowDoor;
    }

    private void ShowDoor()
    {
        doorObject.SetActive(true);
    }

    private void HideDoor()
    {
        doorObject.SetActive(false);
    }
}