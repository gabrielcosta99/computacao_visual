using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class PedestalMovement : MonoBehaviour
{
    // --- Public Variables ---

    [Tooltip("The tag of the player GameObject (e.g., 'Player').")]
    public string playerTag = "Player";

    [Tooltip("The fixed angle (in degrees) to rotate the pedestal around the Y-axis.")]
    public float movementDistance = 1.0f;

    [Tooltip("The distance within which the player can interact.")]
    public float interactionDistance = 2.7f;

    // --- Private Variables ---

    private Transform playerTransform;
    private bool isPlayerNearby = false;
    private bool isPillarMoving = false;

    // --- Unity Methods ---

    void Start()
    {
        // Find the player GameObject using the specified tag
        GameObject playerObject = GameObject.FindWithTag(playerTag);
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player GameObject with tag '" + playerTag + "' not found. Make sure your player is tagged correctly.");
            enabled = false; // Disable the script if the player isn't found
        }
    }

    void Update()
    {
        // 1. Check if the player is within the interaction distance
        CheckPlayerDistance();

        // 2. Handle interaction input if the player is nearby
        if (isPlayerNearby)
        {
            HandleInteractionInput();
        }
    }

    // --- Custom Methods ---

    private void CheckPlayerDistance()
    {
        if (playerTransform == null) return;

        // Calculate the distance between the pedestal and the player
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        //Debug.Log("Distance to player: " + distance);
        // Update the flag
        isPlayerNearby = distance <= interactionDistance;

        if(playerTransform.position.x < transform.position.x)
        {
            movementDistance = Mathf.Abs(movementDistance);
        }
        else
        {
            movementDistance = -Mathf.Abs(movementDistance);
        }

        //// Optional: Provide visual feedback or UI prompts here
        //if (isPlayerNearby)
        //{
        //    // Debug.Log("Player is nearby! Press 'F' to rotate.");
        //}
    }

    private void HandleInteractionInput()
    {
        //transform.position += new Vector3(movementDistance, 0, 0);
        //float duration = 0.5f;
        //StartCoroutine(MovePillarSmoothly(movementDistance, duration));
        //Debug.Log("Pedestal moved by " + movementDistance + " units. New position: " + transform.position);
        float duration = 0.5f;
        // make sure the door isn't already moving
        if (isPillarMoving) return;
        StartCoroutine(MovePillarSmoothly(movementDistance, duration));
        Debug.Log("Pedestal moved by " + movementDistance + " units. New position: " + transform.position);
    }

    private IEnumerator MovePillarSmoothly(float pillarMoveDistance, float pillarMoveDuration)
    {
        isPillarMoving = true; // Mark as moving
        Transform pillarTransform = this.transform;
        Vector3 startPosition = pillarTransform.localPosition;
        // Define the target position in the local X axis
        Vector3 endPosition = startPosition + new Vector3(pillarMoveDistance, 0, 0);
        float timeElapsed = 0f;
        while (timeElapsed < pillarMoveDuration)
        {
            float t = timeElapsed / pillarMoveDuration;
            // Linear Interpolation for smooth movement
            pillarTransform.localPosition = Vector3.Lerp(startPosition, endPosition, t);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        // Snap to final position and clean up this component.
        pillarTransform.localPosition = endPosition;
        isPillarMoving = false; // Mark as not moving
    }
}