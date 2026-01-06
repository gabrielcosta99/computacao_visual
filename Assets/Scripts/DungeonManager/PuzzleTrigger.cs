using UnityEngine;
using System.Collections;

public class PuzzleTrigger : MonoBehaviour
{
    [Header("Target Door")]
    [Tooltip("The ID of the door this puzzle should open when solved.")]
    public GameObject targetDoor; // Puzzle 1 opens Door 2, Puzzle 2 opens Door 3, etc.

    [Header("Reference")]
    [Tooltip("Drag the DungeonManager GameObject here.")]
    public DungeonManager dungeonManager;
    public DoorCloser doorCloser;

    private bool puzzleSolved = false;

    public void OnPuzzleSolved()
    {
        if (!puzzleSolved)
        {
            puzzleSolved = true;

            if (dungeonManager != null)
            {
                dungeonManager.PuzzleComplete(targetDoor.name);
                Debug.Log($"Signalling DungeonManager to open Door {targetDoor.name}.");

                // Change the door colour to indicate it's completed
                dungeonManager.ChangeDoorColour(targetDoor, Color.green);

                // Activate the DoorCloser to close the door to the solved puzzle room when exiting the room
                doorCloser.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogError("DungeonManager reference is missing on the PuzzleTrigger!");
            }
        }
    }

    // Example: A simple trigger for testing
    private void OnTriggerEnter(Collider other)
    {
        // Replace this with your actual puzzle completion check!
        if (other.CompareTag("Player") && !puzzleSolved)
        {
            // For a simple trigger puzzle, just entering opens the next door
            // For a complex puzzle (like the shadow puzzle), you call OnPuzzleSolved() 
            // from the separate script when its conditions are met.

            // OnPuzzleSolved(); 
        }
    }
}