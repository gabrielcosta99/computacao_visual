using UnityEngine;
using TMPro; // Required for using TextMeshPro UI components

public class RoomMessageTrigger : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Drag the TextMeshPro element here from the Hierarchy.")]
    public TextMeshProUGUI screenMessageText;

    [Header("Message Content")]
    [Tooltip("The message to display when the player enters the room.")]
    public string enterMessage = "Welcome to the Old Library.";

    [Tooltip("The message to display when the player exits the room.")]
    public string exitMessage = ""; // Leave blank if you don't want an exit message

    [Tooltip("How long the message stays on screen after the player enters (seconds).")]
    public float messageDuration = 5.0f;

    private float hideTime = 2000f; // Time when the message should be hidden

    void Update()
    {
        Debug.Log("Current Time: " + Time.time + " | Hide Time: " + hideTime);
        // Check if the current time has passed the hide time, and if the text is currently visible
        if (screenMessageText.gameObject.activeSelf && Time.time > hideTime)
        {
            Debug.Log("Hiding Message due to time elapsed");
            HideMessage();
        }
    }

    // Called when another collider enters this trigger
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered has the "Player" tag
        if (other.CompareTag("Player"))
        {
            ShowMessage(enterMessage);
            Debug.Log("Entered Room: " + enterMessage);
            // Calculate the time when the message should automatically disappear
            hideTime = Time.time + messageDuration;
            //Disable the component after triggering once
            //this.enabled = false;
        }
    }

    private void ShowMessage(string message)
    {
        if (screenMessageText != null)
        {
            screenMessageText.text = message;
            // Activate the GameObject if it was inactive
            //screenMessageText.gameObject.SetActive(true);
        }
    }

    private void HideMessage()
    {
        if (screenMessageText != null)
        {
            // Clear the text and/or deactivate the GameObject
            Debug.Log("Hiding Message");
            screenMessageText.text = "";
            screenMessageText.gameObject.SetActive(false);

        }
    }
}