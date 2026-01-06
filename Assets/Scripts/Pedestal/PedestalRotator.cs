using UnityEngine;
using System.Collections;

public class PedestalRotator : MonoBehaviour
{
    // --- Public Variables ---

    [Tooltip("The tag of the player GameObject (e.g., 'Player').")]
    public string playerTag = "Player";

    [Tooltip("The fixed angle (in degrees) to rotate the pedestal around the Y-axis.")]
    public float rotationAngle = 45f;

    [Tooltip("The distance within which the player can interact.")]
    public float interactionDistance = 3f;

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

        // Update the flag
        isPlayerNearby = distance <= interactionDistance;

        // Optional: Provide visual feedback or UI prompts here
        if (isPlayerNearby)
        {
            // Debug.Log("Player is nearby! Press 'F' to rotate.");
        }
    }

    private void HandleInteractionInput()
    {
        //if(Input.GetKeyDown(KeyCode.Q))
        //{
        //    transform.Rotate(0, -rotationAngle, 0, Space.Self);

        //    // Optional: Log the rotation for confirmation
        //    Debug.Log("Pedestal rotated by " + rotationAngle + " degrees. New rotation: " + transform.eulerAngles);
        //}
        //else if(Input.GetKeyDown(KeyCode.E))
        //{
        //    transform.Rotate(0, rotationAngle, 0, Space.Self);

        //    // Optional: Log the rotation for confirmation
        //    Debug.Log("Pedestal rotated by " + rotationAngle + " degrees. New rotation: " + transform.eulerAngles);
        //}

        if(Input.GetKeyDown(KeyCode.F))
        {
            if(isPillarMoving) return;
            //transform.Rotate(0, rotationAngle, 0, Space.Self);
            StartCoroutine(RotatePedestalSmoothly(rotationAngle, 0.5f));
        }
        
    }

    private IEnumerator RotatePedestalSmoothly(float angle, float duration)
    {
        isPillarMoving = true;
        Quaternion initialRotation = transform.rotation;
        Quaternion targetRotation = initialRotation * Quaternion.Euler(0, angle, 0);
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            transform.rotation = Quaternion.Slerp(initialRotation, targetRotation, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.rotation = targetRotation;
        isPillarMoving = false;
    }
}