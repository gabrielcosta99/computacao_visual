using UnityEngine;
using System.Collections; // Required for using Coroutines

public class ShadowPuzzleController : MonoBehaviour
{
    // --- Public References (Drag and Drop in Inspector) ---
    [Header("Puzzle References")]
    public Transform shadowObject; // The Cube the player rotates
    public Transform pointLight;   // The PointLight that casts the shadow
    public GameObject door;         // The Door to open

    // --- Target Success Parameters (Input your known values here) ---
    [Header("Target Success Parameters")]
    // The target rotation (Euler Angles) for the object (e.g., where the shadow aligns)
    public Vector3 targetRotation = new Vector3(-31.535f, -48.6f, 34.49f);
    // The target position for the light
    public Vector3 targetLightPosition = new Vector3(0.203f, 1.330f, 2.459f);


    [Header("Reference")]
    [Tooltip("Drag the DungeonManager GameObject here.")]
    public DungeonManager dungeonManager;
    public DoorCloser doorCloser;
    public GameObject message;


    // --- Tolerance Settings (How close is "close enough") ---
    [Header("Tolerance Settings")]
    // How close the object's rotation must be (in degrees)
    public float rotationTolerance = 5.0f;
    // How close the light's position must be (e.g., 0.5 units)
    public float positionTolerance = 0.5f;

    // --- Puzzle State ---
    private bool isPuzzleSolved = false;
    private bool isDoorMoving = false; // Prevents re-triggering the movement

    void Update()
    {
        // Only check if the puzzle hasn't been solved yet
        if (!isPuzzleSolved)
        {
            CheckPuzzleCompletion();
        }
    }

    private void CheckPuzzleCompletion()
    {
        // --- 1. Check Object Rotation Proximity ---
        bool rotationAligned = IsRotationAligned();

        // --- 2. Check Light Position Proximity ---
        bool lightAligned = IsLightPositionAligned();

        // --- 3. Final Check and Action ---
        if (rotationAligned && lightAligned)
        {
            // Both conditions are met!
            SolvePuzzle();
        }
    }

    private bool IsRotationAligned()
    {
        // Get the current rotation of the shadow object in Euler angles
        Vector3 currentRotation = shadowObject.localEulerAngles;

        // Convert the target Euler angle to a Quaternion
        Quaternion targetQuat = Quaternion.Euler(targetRotation);

        // Get the current Quaternion (localRotation is often safer for objects inside parents)
        Quaternion currentQuat = shadowObject.localRotation;

        // Calculate the angular difference between the two rotations
        float angleDifference = Quaternion.Angle(currentQuat, targetQuat);
        //Debug.Log($"Current Rotation: {currentRotation}, Target Rotation: {targetRotation}, Angle Difference: {angleDifference:F2} degrees.");
        // Check if the difference is within the acceptable tolerance
        if (angleDifference <= rotationTolerance)
        {
            //Debug.Log($"Rotation Aligned: Angle Difference = {angleDifference:F2} degrees.");
            return true;
        }
        return false;
    }

    private bool IsLightPositionAligned()
    {
        // Use the distance formula to check how far the light is from the target position.
        float distance = Vector3.Distance(pointLight.localPosition, targetLightPosition);
        //Debug.Log($"Current Light Position: {pointLight.localPosition}, Target Light Position: {targetLightPosition}, Distance: {distance:F2} units.");

        // Check if the distance is within the acceptable tolerance
        if (distance <= positionTolerance)
        {
            //Debug.Log($"Light Position Aligned: Distance = {distance:F2} units.");
            return true;
        }
        return false;
    }



    private void SolvePuzzle()
    {
        isPuzzleSolved = true;
        Debug.Log("Puzzle Solved! Opening door...");

        Debug.Log("Puzzle Solved! Initiating door opening sequence...");
        dungeonManager.PuzzleComplete(door.name);
        dungeonManager.ChangeDoorColour(door, Color.green);
        doorCloser.gameObject.SetActive(true);

        // Consider disabling this component after success to stop checking
        message.SetActive(false);
        enabled = false;
    }

}