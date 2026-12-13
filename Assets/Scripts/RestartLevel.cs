
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartLevel : MonoBehaviour
{
    public void Restart()
    {
        // Restore normal game speed
        Time.timeScale = 1f;

        // Reload the current level
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}

