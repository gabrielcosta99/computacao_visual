using UnityEngine;
using System.Collections.Generic;

public class DungeonManager : MonoBehaviour
{
    [Header("Door Sequence")]
    [Tooltip("Drag the doors here. Their names in the Hierarchy will be used as keys.")]
    public GameObject[] dungeonDoorsInOrder;

    // We now keep two dictionaries for flexibility
    private Dictionary<int, GameObject> doorsByID = new Dictionary<int, GameObject>();
    private Dictionary<string, int> doorsByName = new Dictionary<string, int>();

    [Header("Door Movement Settings")]
    public float doorMoveDistance = 1.0f;
    public float doorMoveDuration = 1.5f;

    [Header("Starting Door")]
    public int startingDoorID = 1;

    void Awake()
    {
        RegisterDoors();
    }

    void Start()
    {
        OpenDoor(startingDoorID);
    }

    private void RegisterDoors()
    {
        if (dungeonDoorsInOrder.Length == 0)
        {
            Debug.LogError("DungeonManager door list is empty!");
            return;
        }

        for (int i = 0; i < dungeonDoorsInOrder.Length; i++)
        {
            GameObject door = dungeonDoorsInOrder[i];
            int doorID = i + 1;

            // Register by ID
            doorsByID.Add(doorID, door);

            // Register by Name (Ensuring the name is unique)
            if (!doorsByName.ContainsKey(door.name))
            {
                doorsByName.Add(door.name, doorID);
            }
            else
            {
                Debug.LogWarning($"Duplicate door name found: {door.name}. Use unique names for name-based opening!");
            }

            Debug.Log($"Registered Door {doorID}: {door.name}");
        }
    }

    // --- OPEN DOOR OVERLOADS ---

    public void OpenDoor(int doorID)
    {
        if (doorsByID.TryGetValue(doorID, out GameObject door))
            ExecuteOpen(door, doorID.ToString());
        else
            Debug.LogError($"Door ID {doorID} not found!");
    }

    public void OpenDoor(string doorName)
    {
        if (doorsByName.TryGetValue(doorName, out int doorId))
        {
            GameObject door = doorsByID[doorId];
            ExecuteOpen(door, doorName);
        }
        else
            Debug.LogError($"Door Name '{doorName}' not found!");
    }

    private void ExecuteOpen(GameObject door, string identifier)
    {
        ChangeDoorColour(door, Color.white);

        if (door.GetComponent<DoorMovementRoutine>() == null)
        {
            DoorMovementRoutine doorMover = door.AddComponent<DoorMovementRoutine>();
            doorMover.StartMovement(doorMoveDistance, doorMoveDuration);
            Debug.Log($"Opening Door: {identifier}");
        }
    }

    public void PuzzleComplete(int doorID)
    {
        OpenDoor(doorID);
        OpenDoor(doorID + 1);
    }
    public void PuzzleComplete(string doorName)
    {
        if (doorsByName.TryGetValue(doorName, out int doorId))
        {
            PuzzleComplete(doorId);
        }
    }

    // --- CLOSE DOOR OVERLOADS ---

    public void CloseDoor(int doorID)
    {
        if (doorsByID.TryGetValue(doorID, out GameObject door))
            ExecuteClose(door, doorID.ToString());
    }

    public void CloseDoor(string doorName)
    {
        if (doorsByName.TryGetValue(doorName, out int doorId))
        {
            GameObject door = doorsByID[doorId];
            ExecuteClose(door, doorName);
        }
    }

    private void ExecuteClose(GameObject door, string identifier)
    {
        if (door.GetComponent<DoorMovementRoutine>() == null)
        {
            DoorMovementRoutine doorMover = door.AddComponent<DoorMovementRoutine>();
            doorMover.StartMovement(-doorMoveDistance, doorMoveDuration);
            Debug.Log($"Closing Door: {identifier}");
        }
    }

    // --- COLOUR CHANGE ---

    public void ChangeDoorColour(GameObject door, Color newColor)
    {
        Renderer doorRenderer = door.GetComponent<Renderer>();
        Debug.Log($"Changing color of Door {door.name} to {newColor}");
        if (doorRenderer != null)
        {
            doorRenderer.material.color = newColor;
            Debug.Log($"Changed color of Door {door.name} to {newColor}");
        }
    }

    // This keeps your old method signature working if you still have scripts using IDs for color
    public void ChangeDoorColour(int doorID, Color newColor)
    {
        if (doorsByID.TryGetValue(doorID, out GameObject door))
            ChangeDoorColour(door, newColor);
    }

}