using UnityEngine;

public class ShowDirection : MonoBehaviour
{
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

    [Header("Emission Settings")]
    [Tooltip("The color/intensity to set when light is hitting.")]
    public Color activeEmissionColor = Color.white * 5f;
    [Tooltip("The color/intensity to set when light is NOT hitting.")]
    public Color inactiveEmissionColor = Color.black;

    void Start()
    {
        CreateLightBeam();
    }

    void Update()
    {
        if (beamObject != null && showBeam)
        {
            beamObject.SetActive(true);
            UpdateBeamScale();

            // FIXED: Use 0-1 range for colors, not 0-255
            Color beamColor = new Color(1f, 1f, 1f, 0.3f);
            beamRenderer.material.color = beamColor;
        }
        else if (beamObject != null)
        {
            beamObject.SetActive(false);
        }
    }

    void CreateLightBeam()
    {
        beamObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beamObject.name = "LightBeam";
        beamObject.transform.parent = transform;

        Destroy(beamObject.GetComponent<Collider>());

        // FIXED: Rotation is correct (90° to point along Z-axis)
        beamObject.transform.localRotation = Quaternion.Euler(90, 0, 0);

        beamRenderer = beamObject.GetComponent<MeshRenderer>();

        if (beamMaterial != null)
        {
            beamRenderer.material = beamMaterial;
        }
        else
        {
            // FIXED: Use a better shader for transparency
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(1f, 1f, 1f, 0.3f);
            beamRenderer.material = mat;
        }
    }

    void UpdateBeamScale()
    {
        RaycastHit hit;
        float beamLength = 100f; // Default max range

        if (Physics.Raycast(transform.position, transform.forward, out hit, 100f))
        {
            beamLength = hit.distance;
            //Debug.Log("Light hit: " + hit.collider.gameObject.name);
            Debug.DrawLine(transform.position, hit.point, Color.green);
        }

        // FIXED: Cylinder positioning logic
        // When rotated 90° on X, the cylinder's height extends along the local Z-axis
        // Position at half the beam length in local Z
        beamObject.transform.localPosition = new Vector3(0, 0, beamLength * 0.5f + 0.3f); //take into account the offset of the collider

        // FIXED: Scale logic
        // Y controls the cylinder's height (which is now pointing along Z due to rotation)
        // We need Y = beamLength to get the correct length
        float beamWidth = 0.5f; // Adjust this for beam thickness
        beamObject.transform.localScale = new Vector3(beamWidth, beamLength * 0.5f, beamWidth);

        //Debug.Log($"Beam length: {beamLength}, local pos: {beamObject.transform.localPosition}, local scale: {beamObject.transform.localScale}");
    }
}