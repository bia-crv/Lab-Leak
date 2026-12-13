
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class GasHazardDamage : MonoBehaviour
{
    [Header("Gas Reference")]
    [SerializeField] private ParticleSystem gasParticles;

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;

        if (gasParticles == null)
        {
            Debug.LogWarning(
                "Gas Particle System not connected!",
                this
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckDamage(other);
    }

    private void CheckDamage(Collider2D other)
    {
        // No damage when gas is OFF
        if (gasParticles == null || !gasParticles.isEmitting)
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage();
        }
    }
}
