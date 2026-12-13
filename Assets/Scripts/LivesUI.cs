
using UnityEngine;
using TMPro;

public class LivesUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text livesText;

    private void Start()
    {
        if (playerHealth != null)
        {
            playerHealth.LivesChanged += UpdateLives;
            UpdateLives(playerHealth.CurrentLives);
        }
        else
        {
            Debug.LogError("Player Health is not assigned!");
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.LivesChanged -= UpdateLives;
        }
    }

    private void UpdateLives(int lives)
    {
        if (livesText == null) return;

        if (lives == 3)
            livesText.text = "♥ ♥ ♥";
        else if (lives == 2)
            livesText.text = "♥ ♥";
        else if (lives == 1)
            livesText.text = "♥";
        else
            livesText.text = "";
    }
}
