using UnityEngine;

public class Billboard : MonoBehaviour
{
    // Make this a public field so you can assign the camera in the Inspector.
    //public Camera targetCamera;

    public Transform targetCameraTransform;

    void Start()
    {
        // Check if a camera has been assigned in the Inspector.
        if (targetCameraTransform == null)
        {
            // Fallback: If no camera is assigned, try to use the main camera (optional).
            // You might want to remove this if you strictly require a manual assignment.
            Debug.LogWarning($"Billboard on {gameObject.name} has no Target Camera assigned. Falling back to Camera.main.");
            targetCameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (targetCameraTransform == null)
        {
            return;
        }

        // 1. Calculate the direction from the Billboard to the Camera.
        Vector3 directionToCamera = transform.position - targetCameraTransform.position;

        // 2. IMPORTANT: Zero out the Y component of the direction vector.
        // This flattens the direction vector onto the XZ plane, 
        // preventing the canvas from tilting up or down.
        directionToCamera.y = 0;

        // 3. Create the rotation, ensuring the object is always upright.
        // The rotation will only be applied around the vertical (Y) axis.
        transform.rotation = Quaternion.LookRotation(directionToCamera);
    }
}