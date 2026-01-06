using UnityEngine;
using System.Collections;

public class DoorMovementRoutine : MonoBehaviour
{
    // Public method for the DungeonManager to call
    public void StartMovement(float distance, float duration)
    {
        StartCoroutine(MoveDoorSmoothly(distance, duration));
    }

    private IEnumerator MoveDoorSmoothly(float doorMoveDistance, float doorMoveDuration)
    {
        Transform doorTransform = this.transform;
        Vector3 startPosition = doorTransform.localPosition;

        // Define the target position in the local Y axis
        Vector3 endPosition = startPosition + new Vector3(0, doorMoveDistance, 0);

        float timeElapsed = 0f;

        while (timeElapsed < doorMoveDuration)
        {
            float t = timeElapsed / doorMoveDuration;

            // Linear Interpolation for smooth movement
            doorTransform.localPosition = Vector3.Lerp(startPosition, endPosition, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // Snap to final position and clean up this component.
        doorTransform.localPosition = endPosition;
        Destroy(this);
    }
}