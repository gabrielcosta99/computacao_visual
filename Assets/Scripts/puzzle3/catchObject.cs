using UnityEditor.EditorTools;
using UnityEngine;

public class catchObject : MonoBehaviour
{
    private fogPuzzle puzzleManager;

    void Start()
    {
        // Find the RoomManager in the parent object
        puzzleManager = GetComponentInParent<fogPuzzle>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the thing that entered the trigger is the Player
        if (other.CompareTag("Player"))
        {
            // Signal the manager
            if (puzzleManager != null)
            {
                puzzleManager.ClearRoom();
            }

            // Make the object disappear
            Destroy(this.gameObject);
        }
    }
}