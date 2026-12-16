using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class LaserBeam : MonoBehaviour
{
    [Header("Laser Timing")]
    [SerializeField] private float activeTime = 2f;
    [SerializeField] private float inactiveTime = 2f;
    [SerializeField] private float warningTime = 0.5f;
    [SerializeField] private float startDelay = 0f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem sparks;

    private LineRenderer lineRenderer;
    private BoxCollider2D laserCollider;
    private float normalWidth;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        laserCollider = GetComponent<BoxCollider2D>();

        laserCollider.isTrigger = true;
        normalWidth = lineRenderer.startWidth;

        // Laser starts fully OFF (no fake beam during startDelay)
        SetLaser(false);
    }

    private IEnumerator Start()
    {
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Warning: thin beam, no damage
            lineRenderer.enabled = true;
            SetWidth(normalWidth * 0.3f);
            yield return new WaitForSeconds(warningTime);

            // Laser ON: full beam + damage
            SetWidth(normalWidth);
            SetLaser(true);
            yield return new WaitForSeconds(activeTime);

            // Laser OFF
            SetLaser(false);
            yield return new WaitForSeconds(inactiveTime);
        }
    }

    private void SetLaser(bool active)
    {
        lineRenderer.enabled = active;
        laserCollider.enabled = active;

        if (sparks != null)
        {
            if (active) sparks.Play();
            else sparks.Stop();
        }
    }

    private void SetWidth(float width)
    {
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;
    }

    // Stay = damage while Bolt remains inside the beam
    // (PlayerHealth already has 1.5s invulnerability)
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
            health.TakeDamage();
    }
}