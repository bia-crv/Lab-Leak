

using UnityEngine;

public class PressureSwitch : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private DoorOpening securityDoor;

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

            Debug.Log("Interruptor ativado!");

            if (securityDoor != null)
            {
                securityDoor.OpenDoor();
            }
            else
            {
                Debug.LogWarning(
                    "SecurityDoor não foi configurada!"
                );
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Crate"))
        {
            isPressed = false;

            Debug.Log("Caixa removida do interruptor.");
        }
    }
}
