using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
    // The speed of rotation in degrees per second for all axes
    public float rotationSpeed = 90.0f;

    void Update()
    {
        // 1. Calculate Horizontal Rotation (Yaw - Spinning left/right)
        // Rotation around the Y-axis (Vector3.up)

        float yawAmount = 0f;

        if (Input.GetKeyDown(KeyCode.J)) // Rotate Left
        {
            //yawAmount = 1f;
            //transform.Rotate(transform.rotation.x-rotationSpeed, transform.rotation.y, transform.rotation.z); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x - rotationSpeed, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        }
        else if (Input.GetKeyDown(KeyCode.K)) // Rotate Right
        {
            //yawAmount = -1f;
            //transform.Rotate(transform.rotation.x+rotationSpeed, transform.rotation.y, transform.rotation.z); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x + rotationSpeed, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        }

        // 2. Calculate Vertical Rotation (Pitch - Tilting up/down)
        // Rotation around the X-axis (Vector3.right)

        float pitchAmount = 0f;

        if (Input.GetKeyDown(KeyCode.U)) // Rotate Up
        {
            //pitchAmount = 1f;
            //transform.Rotate(transform.rotation.x, transform.rotation.y - rotationSpeed, transform.rotation.z); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y - rotationSpeed, transform.rotation.eulerAngles.z);
        }
        else if (Input.GetKeyDown(KeyCode.I)) // Rotate Down
        {
            //pitchAmount = -1f;
            //transform.Rotate(transform.rotation.x, transform.rotation.y + rotationSpeed, transform.rotation.z); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y + rotationSpeed, transform.rotation.eulerAngles.z);
        }

        if (Input.GetKeyDown(KeyCode.N)) // Rotate Up
        {
            //pitchAmount = 1f;
            //transform.Rotate(transform.rotation.x, transform.rotation.y , transform.rotation.z - rotationSpeed); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z - rotationSpeed);
        }
        else if (Input.GetKeyDown(KeyCode.M)) // Rotate Down
        {
            //pitchAmount = -1f;
            //transform.Rotate(transform.rotation.x, transform.rotation.y + rotationSpeed, transform.rotation.z + rotationSpeed); // Adjust for spotlight orientation if needed
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z + rotationSpeed);
        }

        // --- Apply Rotations ---

        // Use Time.deltaTime to ensure smooth, frame-rate independent rotation
        //float angleToRotate = rotationSpeed * Time.deltaTime;
        float angleToRotate = rotationSpeed;

        // Apply Yaw (Horizontal Spin)
        if (yawAmount != 0f)
        {
            // Rotation around the object's local Y-axis
            //transform.Rotate(Vector3.up, yawAmount * angleToRotate, Space.Self);

        }

        // Apply Pitch (Vertical Tilt)
        if (pitchAmount != 0f)
        {
            // Rotation around the object's local X-axis
            //transform.Rotate(Vector3.right, pitchAmount * angleToRotate, Space.Self);
        }
    }
}