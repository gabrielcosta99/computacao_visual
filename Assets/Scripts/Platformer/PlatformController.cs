using UnityEngine;
using System.Collections; // Required for using Coroutines

public class PlatformController : MonoBehaviour
{
    // --- Public References (Drag and Drop in Inspector) ---
    [Header("Puzzle References")]
    public Transform playerObject; // The Cube the player rotates
    public GameObject ring;         // The Ring to touch
    public GameObject door;         // The Door to open

    // --- Target Success Parameters (Input your known values here) ---
    [Header("Target Success Parameters")]
    // The target position for the ring
    public Vector3 targetPosition = new Vector3(0.0f, 2.27f, 12.5f);


    [Header("Reference")]
    [Tooltip("Drag the DungeonManager GameObject here.")]
    public DungeonManager dungeonManager;
    public DoorCloser doorCloser;
    public GameObject message;

    // --- Tolerance Settings (How close is "close enough") ---
    [Header("Tolerance Settings")]
    // How close the position must be (e.g., 0.1 units)
    public float positionTolerance = 0.1f;


    // --- Puzzle State ---
    private bool isPuzzleSolved = false;
    private bool isDoorMoving = false; // Prevents re-triggering the movement

    void Update()
    {
        // Only check if the puzzle hasn't been solved yet
        if (!isPuzzleSolved)
        {
            IsPositionAligned();
        }
    }


    private void IsPositionAligned()
    {
        // Use the distance formula to check how far the light is from the target position.
        float distance = Vector3.Distance(playerObject.localPosition, targetPosition);

        // Check if the distance is within the acceptable tolerance
        if (distance <= positionTolerance)
        {
            //Debug.Log($"Light Position Aligned: Distance = {distance:F2} units.");
            SolvePuzzle();
        }
    }



    private void SolvePuzzle()
    {
        isPuzzleSolved = true;
        Debug.Log("Target Reached! Opening door...");

        Debug.Log("Target Reached! Initiating door opening sequence...");
        dungeonManager.PuzzleComplete(door.name);
        dungeonManager.ChangeDoorColour(door, Color.green);
        doorCloser.gameObject.SetActive(true);

        // Consider disabling this component after success to stop checking
        message.SetActive(false);
        enabled = false;
    }

}