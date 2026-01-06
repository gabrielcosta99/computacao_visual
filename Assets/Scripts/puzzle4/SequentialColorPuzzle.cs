using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using System.Collections; // Required for Coroutines

public class SequentialColorPuzzle : MonoBehaviour
{
    [Header("Lights")]
    public GameObject redLight;
    public GameObject greenLight;
    public GameObject blueLight;


    public GameObject greenDoor;
    public GameObject yellowDoor;
    public GameObject magentaDoor;
    public GameObject finalDoor;

    [Header("Door Movement Settings")]
    public float doorMoveDistance = 1.0f;
    public float doorMoveDuration = 1.5f;

    public CrystalBeamController beamController;


    [Header("References")]
    public DungeonManager dungeonManager;
    public DoorCloser doorCloser;

    //public MeshRenderer doorRenderer; // To change the door's "hint" color

    private int currentStep = 1;

    void Update()
    {
        // We check the status of each light
        bool redOn = redLight.transform.GetComponent<Light>().isActiveAndEnabled;
        bool greenOn = greenLight.transform.GetComponent<Light>().isActiveAndEnabled;
        bool blueOn = blueLight.transform.GetComponent<Light>().isActiveAndEnabled;
        Debug.Log($"Step {currentStep} - R:{redOn} G:{greenOn} B:{blueOn}");

        Color currentMix = CalculateCurrentColor(); // Red+Blue = Magenta, etc.
        bool anyLightHitting = (redOn || greenOn || blueOn);

        beamController.UpdateBeam(currentMix, anyLightHitting);
        switch (currentStep)
        {
            case 1: // Need GREEN
                //UpdateDoorHint(Color.green);

                if (greenOn && !redOn && !blueOn)
                {
                    unlockDoor(greenDoor);
                    AdvanceStep();

                }
                break;

            case 2: // Need YELLOW (Red + Green)
                //UpdateDoorHint(Color.yellow);
                if (redOn && greenOn && !blueOn) {
                    unlockDoor(yellowDoor);
                    AdvanceStep();
                }
                break;

            case 3: // Need MAGENTA (Red + Blue)
                //UpdateDoorHint(new Color(1, 0, 1)); // Magenta
                if (redOn && blueOn && !greenOn) {
                    unlockDoor(magentaDoor);
                    AdvanceStep();
                }
                break;

            case 4: // Need WHITE (All three)
                //UpdateDoorHint(Color.white);
                if (redOn && greenOn && blueOn) {
                    SolveFinalPuzzle();
                }
                break;
        }
        
    }

    Color CalculateCurrentColor()
    {
        bool redOn = redLight.transform.GetComponent<Light>().isActiveAndEnabled;
        bool greenOn = greenLight.transform.GetComponent<Light>().isActiveAndEnabled;
        bool blueOn = blueLight.transform.GetComponent<Light>().isActiveAndEnabled;
        float r = redOn ? 1.0f : 0.0f;
        float g = greenOn ? 1.0f : 0.0f;
        float b = blueOn ? 1.0f : 0.0f;
        return new Color(r, g, b);
    }

    void AdvanceStep()
    {
        currentStep++;
        Debug.Log("Correct Mix! Moving to Step: " + currentStep);
        // Add a small sound effect or spark here!
    }

    void unlockDoor(GameObject door)
    {
        if (door.GetComponent<DoorMovementRoutine>() == null)
        {
            // Add the movement script and start the process.

            DoorMovementRoutine doorMover = door.AddComponent<DoorMovementRoutine>();
            doorMover.StartMovement(doorMoveDistance, doorMoveDuration);

            Debug.Log($"Opening Door {door.name}");
        }
    }
    //void UpdateDoorHint(Color c)
    //{
    //    doorRenderer.material.color = c;
    //}

    void SolveFinalPuzzle()
    {
        dungeonManager.PuzzleComplete(finalDoor.name);
        dungeonManager.ChangeDoorColour(finalDoor, Color.green);
        doorCloser.gameObject.SetActive(true);
        beamController.DisableBeam();
        beamController.gameObject.SetActive(false);
        redLight.SetActive(false);
        greenLight.SetActive(false);
        blueLight.SetActive(false);

    }

}
