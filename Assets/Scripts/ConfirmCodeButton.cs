


using UnityEngine;
using UnityEngine.InputSystem;

public class ConfirmCodeButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private ColorSequenceManager codeManager;
    [SerializeField] private CountdownTimer countdownTimer;

    [Header("Monitors")]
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
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.fKey.wasPressedThisFrame)
            return;

        Debug.Log("TECLA F DETECTADA!");

        if (player == null)
        {
            Debug.LogWarning("Player nao esta conectado!");
            return;
        }

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        Debug.Log("Distancia do botao: " + distance);

        if (codeConfirmed)
            return;

        if (distance > interactionDistance)
        {
            Debug.Log("Bolt esta longe do botao.");
            return;
        }

        CheckCode();
    }

    private void CheckCode()
    {
        if (codeManager == null)
        {
            Debug.LogWarning(
                "ColorSequenceManager nao conectado!"
            );
            return;
        }

        if (monitors == null || monitors.Length != 3)
        {
            Debug.LogWarning(
                "Os tres monitores nao foram configurados!"
            );
            return;
        }

        // Check each monitor in the correct order
        for (int i = 0; i < 3; i++)
        {
            if (monitors[i] == null)
            {
                Debug.LogWarning(
                    "Monitor " + (i + 1) +
                    " nao esta conectado!"
                );
                return;
            }

            int selected = monitors[i].SelectedColor;
            int correct = codeManager.GetCodeColor(i);

            Debug.Log(
                "Monitor " + (i + 1) +
                " | Selecionado: " + selected +
                " | Correto: " + correct
            );

            if (selected != correct)
            {
                Debug.Log("INCORRECT CODE");

                // Show the error message on screen
                codeManager.ShowResult(false);

                return;
            }
        }

        // Correct security code
        codeConfirmed = true;

        Debug.Log("ACCESS GRANTED!");

        // Show the success message on screen
        codeManager.ShowResult(true);

        // Stop the countdown
        if (countdownTimer != null)
        {
            countdownTimer.StopCountdown();
        }

        // Hide all three monitors
        foreach (MonitorColorSelector monitor in monitors)
        {
            monitor.gameObject.SetActive(false);
        }

        // Remove the invisible blocker
        if (monitorBlocker != null)
        {
            monitorBlocker.SetActive(false);
        }
    }
}
