
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("Timer UI")]
    [SerializeField] private TMP_Text countdownText;

    [Header("Timer Settings")]
    [SerializeField] private float totalTime = 60f;

    private GameObject timerBackground;
    private Coroutine timerCoroutine;
    private float remainingTime;

    private void Awake()
    {
        // Find the timer background inside Level01Canvas
        Transform background = transform.Find("TimerBackground");

        if (background != null)
        {
            timerBackground = background.gameObject;
            timerBackground.SetActive(false);
        }
        else
        {
            Debug.LogWarning("TimerBackground not found!");
        }

        // Hide the numbers at the beginning
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    public void StartCountdown()
    {
        if (timerCoroutine != null)
            return;

        if (countdownText == null)
        {
            Debug.LogWarning("CountdownText is not assigned!");
            return;
        }

        timerCoroutine = StartCoroutine(RunCountdown());
    }

    private IEnumerator RunCountdown()
    {
        remainingTime = totalTime;

        // Show the background and border
        if (timerBackground != null)
            timerBackground.SetActive(true);

        // Show the numbers
        countdownText.color = Color.white;
        countdownText.gameObject.SetActive(true);

        while (remainingTime > 0f)
        {
            UpdateTimerText();
            remainingTime -= Time.deltaTime;
            yield return null;
        }

        remainingTime = 0f;
        UpdateTimerText();

        // Restart Level 1
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.CeilToInt(remainingTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        countdownText.text =
            $"{minutes:00}:{remainingSeconds:00}";

        // Red numbers during the last 10 seconds
        if (remainingTime <= 10f)
        {
            countdownText.color =
                new Color32(255, 48, 48, 255);
        }
        else
        {
            countdownText.color = Color.white;
        }
    }

    public void StopCountdown()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }

        // Hide the entire timer
        if (timerBackground != null)
            timerBackground.SetActive(false);

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
            countdownText.color = Color.white;
        }
    }
}
