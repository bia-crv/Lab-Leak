using UnityEngine;

// Level 3 - Room 3: the final exit.
// Works only after the security code is confirmed, then shows the Victory panel.
public class VictoryExit : MonoBehaviour
{
    [SerializeField] private ConfirmCodeButton confirmButton;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private ColorSequenceManager messageDisplay;

    private bool finished = false;

    private void Awake()
    {
        Collider2D exitCollider = GetComponent<Collider2D>();
        if (exitCollider != null)
            exitCollider.isTrigger = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null || finished)
            return;

        if (!CodeConfirmed())
        {
            Debug.Log("EXIT LOCKED - restart the reactor first");

            if (messageDisplay != null)
                messageDisplay.ShowMessage("<color=#FF6565>EXIT LOCKED</color>\nRESTART THE REACTOR FIRST", 2f);
            return;
        }

        Win(movement);
    }

    // Also checks while Bolt is standing in the exit
    // (e.g. he was already inside when the code was confirmed)
    private void OnTriggerStay2D(Collider2D other)
    {
        if (finished || !CodeConfirmed())
            return;

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement != null)
            Win(movement);
    }

    private bool CodeConfirmed()
    {
        return confirmButton != null && confirmButton.CodeConfirmed;
    }

    private void Win(PlayerMovement movement)
    {
        finished = true;
        movement.enabled = false;

        Debug.Log("LAB SECURED - YOU WIN!");

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
        else
            Debug.LogWarning("Victory Panel is not connected!", this);

        // Freeze the game (lasers, gas, timer) behind the Victory panel
        Time.timeScale = 0f;
    }
}
