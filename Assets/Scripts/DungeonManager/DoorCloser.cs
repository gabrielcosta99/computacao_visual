using UnityEngine;

public class DoorCloser : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("The ID of the door to close when the player passes through.")]
    //public int targetDoorID = 1;
    public GameObject targetDoor;

    [Tooltip("Drag the DungeonManager GameObject here.")]
    public DungeonManager dungeonManager;

    private bool hasClosed = false;

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object that entered is the Player
        // 2. Ensure the door hasn't already been closed by this trigger
        if (other.CompareTag("Player") && !hasClosed)
        {
            if (dungeonManager != null)
            {
                // Call the new CloseDoor function on the manager
                dungeonManager.CloseDoor(targetDoor.name);

                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogError("DoorCloser is missing the DungeonManager reference!");
            }
        }
    }
}