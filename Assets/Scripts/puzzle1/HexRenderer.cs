using UnityEngine;

// This script generates a 2D hexagon mesh and sets its transform.
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class HexagonGenerator : MonoBehaviour
{
    // --- Mesh Generation Parameters ---
    public float radius = 1.0f;
    public Color meshColor = Color.green;
    public Material hexMaterial;

    // --- Transform Parameters (NEW) ---
    public Vector3 targetPosition = new Vector3(0.007f, 0.362f, -4.817f);
    public Vector3 targetRotationEuler = new Vector3(180.522f, -90f, 90f);
    public Vector3 targetScale = new Vector3(0.278f, 0.400f, 0.2499f);

    void Start()
    {
        GenerateHexagon();
        ApplyTransformParameters(); 
    }

    private void GenerateHexagon()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        meshFilter.mesh = mesh;

        // --- define vertices ---
        Vector3[] vertices = new Vector3[7];
        vertices[0] = Vector3.zero;

        for (int i = 0; i < 6; i++)
        {
            float angle_deg = 60f * i;
            float angle_rad = Mathf.Deg2Rad * angle_deg;
            float x = radius * Mathf.Cos(angle_rad);
            float z = radius * Mathf.Sin(angle_rad);
            vertices[i + 1] = new Vector3(x, 0f, z);
        }

        // --- define triangles ---
        int[] triangles = new int[6 * 3];

        for (int i = 0; i < 6; i++)
        {
            triangles[i * 3 + 0] = 0;
            int currentCorner = i + 1;
            int nextCorner = (i < 5) ? i + 2 : 1;
            triangles[i * 3 + 1] = currentCorner;
            triangles[i * 3 + 2] = nextCorner;
        }

        // --- define UVs and normals ---
        Vector2[] uvs = new Vector2[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x / (2 * radius) + 0.5f, vertices[i].z / (2 * radius) + 0.5f);
        }

        // --- apply data to mesh ---
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // --- apply material ---
        if (hexMaterial != null)
        {
            meshRenderer.sharedMaterial = hexMaterial;
        }
        else if (meshRenderer.sharedMaterial == null)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = meshColor;
            // enable emission and activate it
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", meshColor * 0.5f);


            meshRenderer.sharedMaterial = material;
        }
    }

    /// <summary>
    /// Applies the position, rotation, and scale to the GameObject's Transform.
    /// </summary>
    private void ApplyTransformParameters()
    {
        Transform objTransform = this.transform;
        objTransform.localPosition = targetPosition;
        objTransform.localRotation = Quaternion.Euler(targetRotationEuler);
        objTransform.localScale = targetScale;

        Debug.Log("Hexagon transform set successfully!");
    }
}