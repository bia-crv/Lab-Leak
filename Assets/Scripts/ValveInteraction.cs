
using UnityEngine;
using UnityEngine.InputSystem;

public class ValveInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject gasLeak;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1.2f;

    private SpriteRenderer valveRenderer;
    private bool isClosed = false;

    // Allows other scripts to check if the valve is closed
    public bool IsClosed => isClosed;

    private void Awake()
    {
        valveRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isClosed || player == null || gasLeak == null)
            return;

        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        if (distance > interactionDistance)
            return;

        CloseValve();
    }

    private void CloseValve()
    {
        isClosed = true;

        gasLeak.SetActive(false);

        if (valveRenderer != null)
        {
            valveRenderer.color = new Color32(130, 130, 130, 255);
        }

        Debug.Log("VALVE CLOSED - GAS STOPPED!");
    }
}
