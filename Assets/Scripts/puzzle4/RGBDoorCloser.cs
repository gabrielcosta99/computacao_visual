using UnityEngine;

public class CloseRGBDoors : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("The ID of the door to close when the player passes through.")]
    //public int targetDoorID = 1;
    public GameObject[] RGBDoors;

    [Header("Door Movement Settings")]
    public float doorMoveDistance = 1.0f;
    public float doorMoveDuration = 1.5f;

    private bool hasClosed = false;

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object that entered is the Player
        // 2. Ensure the door hasn't already been closed by this trigger
        if (other.CompareTag("Player") && !hasClosed)
        {
            for (int i = 0; i < RGBDoors.Length; i++)
            {
                GameObject door = RGBDoors[i];
                CloseDoor(door);
            }
            //gameObject.SetActive(false);

        }
    }

    private void CloseDoor(GameObject door)
    {
        if (door.GetComponent<DoorMovementRoutine>() == null)
        {
            DoorMovementRoutine doorMover = door.AddComponent<DoorMovementRoutine>();
            doorMover.StartMovement(-doorMoveDistance, doorMoveDuration);
        }
    }
}
