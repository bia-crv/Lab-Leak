using UnityEngine;
using UnityEngine.InputSystem;

// Level 3 - Room 3: press F next to the reactor.
// With all fuses, the reactor starts and shows the 4-colour security code.
public class ReactorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private ColorSequenceManager codeManager;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1f;

    [Header("Visual")]
    [SerializeField] private Color activeColor = new Color32(120, 255, 170, 255);
    [SerializeField] private float pulseSpeed = 4f;

    private SpriteRenderer reactorRenderer;
    private bool activated = false;

    private void Awake()
    {
        reactorRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Glow effect after the reactor is activated
        if (activated && reactorRenderer != null)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            reactorRenderer.color = Color.Lerp(Color.white, activeColor, t);
        }

        if (activated || player == null || Keyboard.current == null)
            return;

        if (!Keyboard.current.fKey.wasPressedThisFrame)
            return;

        float distance = Vector2.Distance(player.position, transform.position);
        if (distance > interactionDistance)
            return;

        if (FuseCounter.Count < FuseCounter.TotalFuses)
        {
            if (codeManager != null)
            {
                codeManager.ShowMessage(
                    "<color=#FF6565>REACTOR OFFLINE</color>\n" +
                    "FUSES " + FuseCounter.Count + "/" + FuseCounter.TotalFuses,
                    2f
                );
            }
            return;
        }

        activated = true;
        Debug.Log("REACTOR ACTIVATED - SHOWING SECURITY CODE");

        if (codeManager != null)
            codeManager.ShowSequence();
    }
}
