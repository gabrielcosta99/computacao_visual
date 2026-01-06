using UnityEngine;
using System.Collections; // Required for Coroutines

public class CrystalBeamController : MonoBehaviour
{
    [Header("References")]
    public GameObject beamCylinder; // Drag your cylinder here
    public Transform targetDoor;    // The door it points to
    public Transform origin;

    [Header("Settings")]
    public float beamRadius = 0.1f;
    public Color beamColor = Color.white;

    private Renderer beamRenderer;
    private bool isPendingDisable = false;

    void Start()
    {
        beamRenderer = beamCylinder.GetComponent<Renderer>();
        beamCylinder.SetActive(false); // Hide at start
    }

    public void DisableBeam()
    {
        StartCoroutine(DisableBeamAfterDelay(0.1f));
    }
    private IEnumerator DisableBeamAfterDelay(float delay)
    {
        isPendingDisable = true;

        // Keep the beam visible and white for the final second
        UpdateBeam(Color.white, true);

        // Wait for 1 second
        yield return new WaitForSeconds(delay);

        // Finally hide it
        beamCylinder.SetActive(false);
        isPendingDisable = false;

    }


    public void UpdateBeam(Color mixedColor, bool isActive)
    {
        if(isPendingDisable) return;

        Debug.Log($"Updating beam. Active: {isActive}, Color: {mixedColor}");
        if (!isActive)
        {
            beamCylinder.SetActive(false);
            return;
        }

        beamCylinder.SetActive(true);

        // 1. Position the beam halfway between the crystal and the door
        Vector3 startPos = origin.position; // Crystal position
        Vector3 endPos = targetDoor.position;
        beamCylinder.transform.position = (startPos + endPos) / 2f;

        // 2. Point the cylinder at the door
        // Unity cylinders are tall on the Y-axis, so we look at the target
        // and then rotate 90 degrees on the X-axis so the "top" faces the door.
        beamCylinder.transform.LookAt(endPos);
        beamCylinder.transform.Rotate(90, 0, 0);

        // 3. Scale the cylinder
        float distance = Vector3.Distance(startPos, endPos);
        // Cylinder height is 2 units by default, so scale Y by distance / 2
        beamCylinder.transform.localScale = new Vector3(beamRadius, distance / 370f, beamRadius);

        // 4. Update Color
        beamRenderer.material.color = mixedColor;
    }
}