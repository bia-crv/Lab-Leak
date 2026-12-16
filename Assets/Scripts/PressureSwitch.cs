using UnityEngine;

public class PressureSwitch : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private DoorOpening securityDoor;

    [Header("Crate Snap")]
    [Tooltip("Moves the crate to the centre of the switch when it is released on it")]
    [SerializeField] private bool snapCrateToCenter = true;

    private bool isPressed = false;

    public bool IsPressed => isPressed;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Crate"))
            return;

        Rigidbody2D crateBody = other.attachedRigidbody;

        if (crateBody == null)
            return;

        // Activate only when Bolt releases the crate
        if (crateBody.bodyType == RigidbodyType2D.Kinematic &&
            !isPressed)
        {
            isPressed = true;

            // Put the crate exactly on the switch
            // (so it also blocks the laser in Level 3 - Room 2)
            if (snapCrateToCenter)
            {
                Vector2 offset =
                    (Vector2)other.bounds.center - crateBody.position;

                crateBody.position =
                    (Vector2)transform.position - offset;

                crateBody.transform.position = new Vector3(
                    crateBody.position.x,
                    crateBody.position.y,
                    crateBody.transform.position.z
                );
            }

            Debug.Log("Switch activated!");

            if (securityDoor != null)
            {
                securityDoor.OpenDoor();
            }
            else
            {
                Debug.LogWarning(
                    "SecurityDoor is not connected!"
                );
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Crate"))
        {
            isPressed = false;

            Debug.Log("Crate removed from the switch.");
        }
    }
}
