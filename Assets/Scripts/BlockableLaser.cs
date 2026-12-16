using UnityEngine;

// Fixed laser (always ON) that STOPS at the first solid object it hits:
// walls, the crate, or Bolt. Triggers (switch, exit) are ignored.
// Used in Room 2: the crate on the switch blocks the beam.
[RequireComponent(typeof(LineRenderer))]
public class BlockableLaser : MonoBehaviour
{
    [Header("Beam")]
    [SerializeField] private Vector2 direction = Vector2.up;
    [SerializeField] private float maxDistance = 4.1f;
    [Tooltip("Ray starts a bit away from the emitter so it does not hit the wall it is attached to")]
    [SerializeField] private float startOffset = 0.15f;

    [Header("Effects")]
    [Tooltip("Optional: sparks that move to the point where the beam hits")]
    [SerializeField] private ParticleSystem sparks;

    private LineRenderer line;
    private ContactFilter2D filter;
    private readonly RaycastHit2D[] hits = new RaycastHit2D[10];

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;

        // Ignore trigger colliders (pressure switch, exit, etc.)
        filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.useLayerMask = false;
    }

    private void Update()
    {
        Vector2 origin = transform.position;
        Vector2 dir = direction.normalized;
        Vector2 rayStart = origin + dir * startOffset;
        float rayLength = maxDistance - startOffset;
        Vector2 end = rayStart + dir * rayLength;

        Collider2D blocker = null;
        float closest = rayLength;

        int count = Physics2D.Raycast(rayStart, dir, filter, hits, rayLength);

        // Find the closest solid object (skip the laser's own children)
        for (int i = 0; i < count; i++)
        {
            Collider2D col = hits[i].collider;

            if (col == null || col.transform.IsChildOf(transform))
                continue;

            if (hits[i].distance < closest)
            {
                closest = hits[i].distance;
                end = hits[i].point;
                blocker = col;
            }
        }

        line.SetPosition(0, origin);
        line.SetPosition(1, end);

        if (sparks != null)
            sparks.transform.position = end;

        if (blocker == null)
            return;

        // Damage Bolt if he is the first thing the beam touches
        PlayerHealth health = blocker.GetComponentInParent<PlayerHealth>();

        if (health != null)
            health.TakeDamage();
    }
}
