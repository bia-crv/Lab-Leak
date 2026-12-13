
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitLevel01 : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ConfirmCodeButton confirmButton;

    [Header("Next Level")]
    [SerializeField] private string nextScene = "Level02";

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only Bolt can activate the exit
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (isTransitioning)
            return;

        if (confirmButton == null)
        {
            Debug.LogWarning("ConfirmButton is not connected!");
            return;
        }

        // Exit only works after the correct code
        if (!confirmButton.CodeConfirmed)
        {
            Debug.Log("EXIT LOCKED");
            return;
        }

        // Check whether Level 2 is ready
        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogWarning(
                "Level 2 is not added to the build yet!"
            );
            return;
        }

        isTransitioning = true;

        // Open Level 2
        SceneManager.LoadScene(nextScene);
    }
}
