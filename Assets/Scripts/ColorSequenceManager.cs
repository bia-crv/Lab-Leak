using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Shows a random colour code (3 squares in Level 1, 4 in Level 3),
// then starts the countdown and shows the instructions.
// The code length is the number of squares in "Code Squares".
public class ColorSequenceManager : MonoBehaviour
{
    [Header("Security Code UI")]
    [SerializeField] private GameObject securityCodePanel;
    [SerializeField] private Image[] codeSquares = new Image[3];

    [Header("Settings")]
    [SerializeField] private float displayTime = 5f;

    [Header("Instruction Panel")]
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private float instructionTime = 5f;

    [Header("Countdown Timer")]
    [SerializeField] private CountdownTimer countdownTimer;

    private TMP_Text instructionText;
    private Coroutine messageCoroutine;

    private int[] secretCode = new int[0];

    private readonly Color[] availableColors =
    {
        new Color32(41, 120, 237, 255), // Blue
        new Color32(255, 48, 48, 255),  // Red
        new Color32(41, 186, 82, 255)   // Green
    };

    private bool sequenceStarted = false;

    // Number of colours in the code (3 or 4)
    public int CodeLength => codeSquares != null ? codeSquares.Length : 0;

    private void Awake()
    {
        if (countdownTimer == null)
            countdownTimer = GetComponent<CountdownTimer>();

        if (securityCodePanel != null)
            securityCodePanel.SetActive(false);

        if (instructionPanel != null)
        {
            instructionText =
                instructionPanel.GetComponentInChildren<TMP_Text>(true);

            instructionPanel.SetActive(false);
        }
    }

    public void ShowSequence()
    {
        if (sequenceStarted)
            return;

        if (securityCodePanel == null || CodeLength == 0)
        {
            Debug.LogWarning("Security Code UI is missing!");
            return;
        }

        for (int i = 0; i < CodeLength; i++)
        {
            if (codeSquares[i] == null)
            {
                Debug.LogWarning("Code square " + (i + 1) + " is missing!");
                return;
            }
        }

        sequenceStarted = true;
        StartCoroutine(DisplaySequence());
    }

    private IEnumerator DisplaySequence()
    {
        // Generate a random code
        secretCode = new int[CodeLength];

        for (int i = 0; i < CodeLength; i++)
        {
            secretCode[i] = Random.Range(0, availableColors.Length);
            codeSquares[i].color = availableColors[secretCode[i]];
        }

        // Show the code
        securityCodePanel.SetActive(true);

        yield return new WaitForSeconds(displayTime);

        securityCodePanel.SetActive(false);

        // Start the countdown
        if (countdownTimer != null)
            countdownTimer.StartCountdown();

        // Show the instructions
        ShowMessage(
            "SET MONITOR COLORS USING E\n" +
            "<color=#8CE5B0>PRESS F AT GREEN BUTTON TO CONFIRM</color>",
            instructionTime
        );
    }

    // Called after pressing F at the confirm button
    public void ShowResult(bool correct)
    {
        if (correct)
        {
            ShowMessage(
                "<color=#69E6A3>ACCESS GRANTED</color>\n" +
                "EXIT UNLOCKED",
                2f
            );
        }
        else
        {
            ShowMessage(
                "<color=#FF6565>INCORRECT CODE</color>\n" +
                "TRY AGAIN",
                2f
            );
        }
    }

    // Shows a short message in the instruction panel
    // (also used by the reactor in Level 3)
    public void ShowMessage(string message, float duration)
    {
        if (instructionPanel == null || instructionText == null)
        {
            Debug.LogWarning("Instruction Panel is missing!");
            return;
        }

        // Prevent messages from overlapping
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine =
            StartCoroutine(DisplayMessage(message, duration));
    }

    private IEnumerator DisplayMessage(string message, float duration)
    {
        instructionText.text = message;
        instructionPanel.SetActive(true);

        yield return new WaitForSeconds(duration);

        instructionPanel.SetActive(false);
        messageCoroutine = null;
    }

    public bool HasCode => secretCode != null && secretCode.Length == CodeLength && CodeLength > 0;

    public int GetCodeColor(int index)
    {
        return secretCode[index];
    }
}
