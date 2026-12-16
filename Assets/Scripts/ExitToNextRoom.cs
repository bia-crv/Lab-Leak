using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the EXIT object (it needs a Collider2D with Is Trigger checked).
// When Bolt touches it, the next room/scene is loaded.
public class ExitToNextRoom : MonoBehaviour
{
    [Header("Next Room")]
    [SerializeField] private string nextScene = "Level03_Room2";

    [Header("Lock")]
    [Tooltip("Leave checked for now. Later the fuse can unlock the exit by calling Unlock().")]
    [SerializeField] private bool startsUnlocked = true;

    private bool isUnlocked;
    private bool isTransitioning = false;

    private void Awake()
    {
        isUnlocked = startsUnlocked;

        Collider2D exitCollider = GetComponent<Collider2D>();
        if (exitCollider != null)
            exitCollider.isTrigger = true;
        else
            Debug.LogWarning("Exit needs a Collider2D!", this);
    }

    // Call this from another script (for example, when the fuse is collected)
    public void Unlock()
    {
        isUnlocked = true;
        Debug.Log("EXIT UNLOCKED");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only Bolt can use the exit
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (isTransitioning)
            return;

        if (!isUnlocked)
        {
            Debug.Log("EXIT LOCKED");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogWarning(
                "Scene '" + nextScene + "' is not in the Build Settings yet!"
            );
            return;
        }

        isTransitioning = true;
        SceneManager.LoadScene(nextScene);
    }
}
