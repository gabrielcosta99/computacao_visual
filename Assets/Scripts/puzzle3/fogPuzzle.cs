using System.Collections.Generic;
using UnityEngine;

public class fogPuzzle : MonoBehaviour
{

    public GameObject goal;
    public GameObject door;

    [Header("Door Movement Settings")]
    public float doorMoveDistance = 1.0f;
    public float doorMoveDuration = 1.5f;


    [Header("References")]
    public DungeonManager dungeonManager;
    public DoorCloser doorCloser;


    public void ClearRoom()
    {
        Debug.Log("Room Cleared! Opening door...");
        if (dungeonManager != null)
        {
            dungeonManager.PuzzleComplete(door.name);
            dungeonManager.ChangeDoorColour(door, Color.green);
            doorCloser.gameObject.SetActive(true);
        }
    }

}