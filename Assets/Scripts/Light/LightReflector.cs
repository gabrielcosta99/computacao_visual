using UnityEngine;

public class LightReflector : MonoBehaviour
{
    [Header("Light Source")]
    [Tooltip("The primary spotlight that will hit this object")]
    public Light sourceLight;

    [Header("Reflection Settings")]
    [Tooltip("Tag to identify all lights that can be reflected (including reflected lights)")]
    public string reflectableLightTag = "ReflectableLight";

    [Header("Beam Visualization")]
    [Tooltip("Enable visible light beam")]
    public bool showBeam = true;

    [Tooltip("Material for the light beam (use a transparent/additive shader)")]
    public Material beamMaterial;

    private GameObject beamObject;
    private MeshRenderer beamRenderer;

    [Header("Reflection Target")]
    [Tooltip("Optional: The object to aim toward (for visualization only)")]
    public Transform targetObject;

    [Header("Reflection Settings")]
    [Tooltip("Multiplier for reflected light intensity")]
    [Range(0f, 1f)]
    public float reflectionIntensity = 1.0f;
    public float reflectionRange = 100f;

    [Tooltip("Angle threshold to detect if light is hitting (in degrees)")]
    [Range(0f, 180f)]
    public float detectionAngle = 90f;

    [Tooltip("Maximum distance for light detection")]
    public float maxDetectionDistance = 100f;

    private Light reflectedLight;
    //private bool isLightHitting = false;
    private Vector3 hitNormal = Vector3.up; // Store the normal of the surface hit
    Vector3 reflectedDirection;


    // --- Variables for Emission Control ---
    private Renderer mirrorRenderer;
    private MaterialPropertyBlock propertyBlock;
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    [Header("Emission Settings")]
    [Tooltip("The color/intensity to set when light is hitting.")]
    public Color activeEmissionColor = Color.white * 5f; // Highly intense white color
    [Tooltip("The color/intensity to set when light is NOT hitting.")]
    public Color inactiveEmissionColor = Color.black;



    void Start()
    {
        // Create the reflected light as a child of this object
        GameObject lightObj = new GameObject("ReflectedLight");
        lightObj.transform.parent = transform;
        lightObj.transform.localPosition = Vector3.zero;

        reflectedLight = lightObj.AddComponent<Light>();
        reflectedLight.type = LightType.Spot;
        reflectedLight.enabled = false;
        reflectedLight.range = reflectionRange;
        reflectedLight.spotAngle = 45f;


        // --- Initialize Emission Control ---
        mirrorRenderer = GetComponentInChildren<Renderer>();
        if (mirrorRenderer != null)
        {
            // We use a MaterialPropertyBlock to change material properties 
            // without creating a new material instance, which is better for performance.
            propertyBlock = new MaterialPropertyBlock();

            // Set the initial (inactive) emission color
            SetEmission(inactiveEmissionColor);
        }
        else
        {
            Debug.LogWarning("LightReflector: No Renderer found on the object for emission control.");

        }

        // Tag the source light if not already tagged
        if (sourceLight != null && sourceLight.tag != reflectableLightTag)
        {
            sourceLight.tag = reflectableLightTag;
        }

        // Tag the reflected light so other mirrors can detect it
        reflectedLight.tag = reflectableLightTag;

        if (showBeam)
        {
            CreateLightBeam();
        }

    }



    void Update()
    {
        if (sourceLight == null || targetObject == null)
        {
            reflectedLight.enabled = false;
            if (beamObject != null)
            {
                beamObject.SetActive(false);
            }
            Debug.LogWarning(transform.name+" LightReflector: Source light or target object not assigned.");
            return;
        }


        // Find the first light hitting this mirror
        Light hittingLight = FindLightHittingObject();

        if (hittingLight != null)
        {
            reflectedLight.enabled = true;
            SetEmission(activeEmissionColor);

            Vector3 mirrorNormal = transform.forward;
            Vector3 incomingDirection = (transform.position - hittingLight.transform.position).normalized;
            reflectedDirection = Vector3.Reflect(incomingDirection, mirrorNormal);

            reflectedLight.transform.rotation = Quaternion.LookRotation(reflectedDirection);

            reflectedLight.color = hittingLight.color;
            reflectedLight.intensity = hittingLight.intensity * reflectionIntensity;


            // Update beam
            if (beamObject != null && showBeam)
            {
                beamObject.SetActive(true);
                UpdateBeamScale();

                // Update beam color to match light
                Color beamColor = new Color(reflectedLight.color.r, reflectedLight.color.g, reflectedLight.color.b, 0.3f);
                beamRenderer.material.color = beamColor;
            }
        }
        else
        {
            reflectedLight.enabled = false;
            SetEmission(inactiveEmissionColor);
            if (beamObject != null)
            {
                beamObject.SetActive(false);
            }
            Debug.Log(transform.name + " LightReflector: No light hitting the mirror.");
        }
    }


    void CreateLightBeam()
    {
        // Create a cone mesh for the beam
        beamObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beamObject.name = "LightBeam";
        beamObject.transform.parent = transform;

        // Remove the collider
        Destroy(beamObject.GetComponent<Collider>());

        beamRenderer = beamObject.GetComponent<MeshRenderer>();

        if (beamMaterial != null)
        {
            beamRenderer.material = beamMaterial;
        }
        else
        {
            // Create a simple transparent material if none provided
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(reflectedLight.color.r, reflectedLight.color.g, reflectedLight.color.b, 0.3f);
            beamRenderer.material = mat;
        }
    }

    void UpdateBeamScale()
    {
        RaycastHit hit;
        float beamLength = reflectedLight.range;

        if (Physics.Raycast(reflectedLight.transform.position, reflectedDirection, out hit, reflectedLight.range))
        {
            beamLength = hit.distance;
            Debug.DrawLine(reflectedLight.transform.position, hit.point, Color.green);
        }

        // --- 1. Set Scale (Unchanged) ---
        float endRadius = reflectedLight.spotAngle * 0.02f;
        // Scale Y by half the beam length because a Unity Cylinder primitive has a height of 2 units.
        beamObject.transform.localScale = new Vector3(endRadius, beamLength / 2f, endRadius);

        // --- 2. Set Position (Unchanged) ---
        // Position the center of the cylinder at the midpoint of the raycast path in world space.
        beamObject.transform.position = transform.position + (reflectedDirection * (beamLength / 2f));

        // --- 3. Set Rotation (The Roll Correction) ---

        // 1. Get the rotation that makes the Z-axis point along the reflection.
        Quaternion lookRotation = Quaternion.LookRotation(reflectedDirection);

        // 2. Add the combined local space correction:
        //    - Z: -90f (Aligns the cylinder's length/Y-axis to the look direction/Z-axis)
        //    - Y: 90f (Adjusts the roll/twist around the beam's length axis for visual alignment)
        Quaternion rotationCorrection = Quaternion.Euler(0f, 0f, -90f);


        // Combine and apply
        // The rotationCorrection must be multiplied BEFORE the lookRotation if you want
        // the Z and Y correction to be applied *after* the initial alignment. 
        // However, since we are rotating the primitive's local axes to align with the world direction, 
        // the standard multiplication order (Correction * LookRotation) can sometimes be necessary, 
        // but LookRotation * Correction is generally preferred for simple axis alignment.
        beamObject.transform.rotation = lookRotation;

        //Debug.Log($"Beam position: {beamObject.transform.position}, local scale: {beamObject.transform.localScale}, hit distance: {beamLength}");
    }

    // New method to find any light hitting the object
    Light FindLightHittingObject()
    {
        // Find all lights with the reflectable tag
        GameObject[] lightObjects = GameObject.FindGameObjectsWithTag(reflectableLightTag);

        foreach (GameObject lightObj in lightObjects)
        {
            Light light = lightObj.GetComponent<Light>();
            if (light != null && light.enabled && IsLightHittingObject(light))
            {
                return light;
            }
        }

        return null;
    }

    // Modified to accept a Light parameter
    bool IsLightHittingObject(Light light)
    {
        Vector3 directionToObject = (transform.position - light.transform.position).normalized;
        float angle = Vector3.Angle(light.transform.forward, directionToObject);

        if (light.type == LightType.Spot)
        {
            if (angle > light.spotAngle / 2f)
            {
                return false;
            }
        }
        else
        {
            if (angle > detectionAngle)
            {
                return false;
            }
        }

        float distance = Vector3.Distance(transform.position, light.transform.position);
        if (distance > maxDetectionDistance || distance > light.range)
        {
            return false;
        }

        RaycastHit hit;
        if (Physics.Raycast(light.transform.position, directionToObject, out hit, distance))
        {
            if (hit.collider.gameObject == gameObject)
            {
                hitNormal = hit.normal;
                return true;
            }
        }

        return false;
    }

    // --- New Helper Function ---
    void SetEmission(Color color)
    {
        if (mirrorRenderer != null && propertyBlock != null)
        {
            // Get the current property block settings
            mirrorRenderer.GetPropertyBlock(propertyBlock);

            // Set the new emission color
            propertyBlock.SetColor(EmissionColor, color);

            // Apply the changes back to the renderer
            mirrorRenderer.SetPropertyBlock(propertyBlock);
        }
    }

}