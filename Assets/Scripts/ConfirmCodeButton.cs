using UnityEngine;
using UnityEngine.InputSystem;

// Press F next to this button to check the monitor colours.
// Works with 3 monitors (Level 1) or 4 monitors (Level 3).
public class ConfirmCodeButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private ColorSequenceManager codeManager;
    [SerializeField] private CountdownTimer countdownTimer;

    [Header("Monitors (in the same order as the code)")]
    [SerializeField] private MonitorColorSelector[] monitors =
        new MonitorColorSelector[3];

    [Header("Exit")]
    [SerializeField] private GameObject monitorBlocker;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1.5f;

    private bool codeConfirmed = false;

    public bool CodeConfirmed => codeConfirmed;

    private void Update()
    {
        if (codeConfirmed || Keyboard.current == null)
            return;

        if (!Keyboard.current.fKey.wasPressedThisFrame)
            return;

        if (player == null)
        {
            Debug.LogWarning("Player is not connected!");
            return;
        }

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        if (distance > interactionDistance)
            return;

        CheckCode();
    }

    private void CheckCode()
    {
        if (codeManager == null)
        {
            Debug.LogWarning("ColorSequenceManager is not connected!");
            return;
        }

        // The code has not been shown yet
        if (!codeManager.HasCode)
            return;

        if (monitors == null || monitors.Length != codeManager.CodeLength)
        {
            Debug.LogWarning(
                "The number of monitors must match the code length (" +
                codeManager.CodeLength + ")!"
            );
            return;
        }

        // Check each monitor in the correct order
        for (int i = 0; i < monitors.Length; i++)
        {
            if (monitors[i] == null)
            {
                Debug.LogWarning("Monitor " + (i + 1) + " is not connected!");
                return;
            }

            int selected = monitors[i].SelectedColor;
            int correct = codeManager.GetCodeColor(i);

            if (selected != correct)
            {
                Debug.Log("INCORRECT CODE");
                codeManager.ShowResult(false);
                return;
            }
        }

        // Correct security code
        codeConfirmed = true;

        Debug.Log("ACCESS GRANTED!");
        codeManager.ShowResult(true);

        // Stop the countdown
        if (countdownTimer != null)
            countdownTimer.StopCountdown();

        // Hide all monitors
        foreach (MonitorColorSelector monitor in monitors)
            monitor.gameObject.SetActive(false);

        // Remove the invisible blocker (Level 1)
        if (monitorBlocker != null)
            monitorBlocker.SetActive(false);
    }
}
