
using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    [Header("Lives")]
    [SerializeField] private int maxLives = 3;

    [Header("Damage Protection")]
    [SerializeField] private float invulnerabilityTime = 1.5f;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;

    public int CurrentLives { get; private set; }

    public event Action<int> LivesChanged;

    private float nextDamageTime;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        CurrentLives = maxLives;
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void TakeDamage()
    {
        if (CurrentLives <= 0) return;

        if (Time.time < nextDamageTime) return;

        CurrentLives--;
        nextDamageTime = Time.time + invulnerabilityTime;

        Debug.Log("GAS DAMAGE! LIVES: " + CurrentLives);

        LivesChanged?.Invoke(CurrentLives);

        if (CurrentLives <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER!");

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Game Over Panel is not assigned!");
        }
    }
}
