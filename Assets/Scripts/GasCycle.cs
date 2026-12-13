
using System.Collections;
using UnityEngine;

public class GasCycle : MonoBehaviour
{
    [Header("Gas Settings")]
    [SerializeField] private float activeTime = 3f;
    [SerializeField] private float inactiveTime = 3f;

    [Header("Initial Delay")]
    [SerializeField] private float startDelay = 0f;

    private ParticleSystem gasParticles;

    private IEnumerator Start()
    {
        gasParticles = GetComponent<ParticleSystem>();

        if (gasParticles == null)
        {
            Debug.LogError("Particle System not found!");
            yield break;
        }

        // Start with gas OFF
        gasParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        // Wait before starting this gas
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        while (true)
        {
            // Gas ON
            gasParticles.Play();

            yield return new WaitForSeconds(activeTime);

            // Gas OFF
            gasParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            yield return new WaitForSeconds(inactiveTime);
        }
    }
}
