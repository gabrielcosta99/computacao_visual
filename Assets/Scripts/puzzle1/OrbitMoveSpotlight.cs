using UnityEngine;

public class OrbitMoveSpotlight : MonoBehaviour
{
    public Transform centerObject;
    public float rotationSpeed = 45.0f; // Speed of angle change per second
    private float orbitRadius = 3.0f; // Set this in Start/Awake or make it public

    // Angles for horizontal (around Y-axis) and vertical (around X/Z axis) rotation
    private float currentAngleHorizontal = 0.0f;
    private float currentAngleVertical = 0.0f;

    void Start()
    {
        // Calculate the initial distance to use as the orbit radius
        if (centerObject != null)
        {
            orbitRadius = Vector3.Distance(transform.position, centerObject.position);
        }
    }

    void Update()
    {
        // handle horizontal orbit (Q/E) - Orbits left-right
        float horizontalDirection = 0f;
        if (Input.GetKey(KeyCode.Q))
        {
            horizontalDirection = 1f;
        }
        else if (Input.GetKey(KeyCode.E))
        {
            horizontalDirection = -1f;
        }

        // handle vertical orbit (Z/X) - Orbits up-down
        float verticalDirection = 0f;
        if (Input.GetKey(KeyCode.Z))
        {
            verticalDirection = 1f; 
        }
        else if (Input.GetKey(KeyCode.X))
        {
            verticalDirection = -1f; 
        }

 
        // Using Time.deltaTime for frame-rate independence and smooth movement
        currentAngleHorizontal += horizontalDirection * rotationSpeed * Time.deltaTime;
        currentAngleVertical += verticalDirection * rotationSpeed * Time.deltaTime;

        // Limit vertical angle 
        currentAngleVertical = Mathf.Clamp(currentAngleVertical, 0f, 180.0f);

        // Normalize the horizontal angle
        currentAngleHorizontal = Mathf.Repeat(currentAngleHorizontal, 360f);

        // convert to radians
        float hRad = currentAngleHorizontal * Mathf.Deg2Rad;
        float vRad = currentAngleVertical * Mathf.Deg2Rad;

        // --- COMBINE CALCULATIONS FOR 3D POSITION ---

        // The combined calculation uses spherical coordinates to define the position.

        // Y-axis (Vertical height): Determined by vertical angle (vRad)
        float y = orbitRadius * Mathf.Sin(vRad);

        // Radius of the circle on the X-Z plane: This changes as the vertical angle changes
        // It's the projection of the orbitRadius onto the X-Z plane.
        float hRadius = orbitRadius * Mathf.Cos(vRad);

        // X and Z axes (Horizontal plane): Determined by horizontal angle (hRad)
        float x = hRadius * Mathf.Cos(hRad);
        float z = hRadius * Mathf.Sin(hRad);

        // Set the final position relative to the center object
        transform.position = centerObject.position + new Vector3(x, y, z);

        // Always look at the center object
        transform.LookAt(centerObject);
        //transform.Rotate(transform.rotation.x-90, transform.rotation.y, transform.rotation.z); // Adjust for spotlight orientation if needed
        transform.Rotate(transform.rotation.x, transform.rotation.y, transform.rotation.z); // Adjust for spotlight orientation if needed
    }
}