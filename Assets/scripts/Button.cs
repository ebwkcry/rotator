using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [Header("Settings")]
    // Drag your Door object into this slot in the Inspector
    public GameObject doorToHide;

    // This runs the moment something touches the trigger
    private void OnTriggerEnter(Collider other)
    {
        // BUG CHECK 1: Is the physics engine even seeing a collision?
        Debug.Log("--- Trigger Detected ---");
        Debug.Log("Object Name: " + other.gameObject.name);
        Debug.Log("Object Tag: " + other.gameObject.tag);

        // BUG CHECK 2: Check the object itself OR its parent for the "Player" tag
        // (Sometimes the tag is on the parent, but the collider is on a child)
        bool isPlayer = other.CompareTag("Player") ||
                        (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));

        if (isPlayer)
        {
            OpenDoor();
        }
        else
        {
            Debug.LogWarning("Collision ignored: The object is not tagged 'Player'.");
        }
    }

    void OpenDoor()
    {
        // BUG CHECK 3: Is the door variable assigned?
        if (doorToHide != null)
        {
            Debug.Log("Success! Hiding the door: " + doorToHide.name);
            doorToHide.SetActive(false);
        }
        else
        {
            Debug.LogError("ERROR: 'doorToHide' is empty! Drag your door into the script slot in the Inspector.");
        }
    }
}