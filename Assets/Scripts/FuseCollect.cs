using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the FUSE object (it needs a Collider2D).
// When Bolt touches it: the fuse is counted, the room exit unlocks
// and the fuse disappears.
[RequireComponent(typeof(Collider2D))]
public class FuseCollect : MonoBehaviour
{
    [Header("Exit of this room")]
    [SerializeField] private ExitToNextRoom exitToUnlock;

    [Header("Floating Effect")]
    [SerializeField] private float bobHeight = 0.05f;
    [SerializeField] private float bobSpeed = 3f;

    private string fuseId;
    private Vector3 startPosition;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        // Unique name for this fuse, e.g. "Level03_Room1/Fuse"
        fuseId = SceneManager.GetActiveScene().name + "/" + gameObject.name;

        startPosition = transform.position;
    }

    private void Start()
    {
        // Already collected before (e.g. the room was restarted):
        // keep the exit open and hide the fuse
        if (FuseCounter.IsCollected(fuseId))
        {
            UnlockExit();
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        // Small up-and-down movement so the player notices the fuse
        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + Vector3.up * offset;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only Bolt can collect the fuse
        if (other.GetComponentInParent<PlayerMovement>() == null)
            return;

        FuseCounter.Collect(fuseId);
        UnlockExit();

        Destroy(gameObject);
    }

    private void UnlockExit()
    {
        // Room 3 has no exit to unlock (the reactor door uses FuseGate)
        if (exitToUnlock != null)
            exitToUnlock.Unlock();
    }
}
