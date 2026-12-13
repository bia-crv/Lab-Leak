
using UnityEngine;

public class Level2ExitController : MonoBehaviour
{
    [Header("Valve References")]
    [SerializeField] private ValveInteraction valve01;
    [SerializeField] private ValveInteraction valve02;

    [Header("Exit")]
    [SerializeField] private GameObject exitBlocker;

    private bool exitUnlocked = false;

    private void Update()
    {
        if (exitUnlocked) return;

        if (valve01 == null || valve02 == null)
            return;

        if (valve01.IsClosed && valve02.IsClosed)
        {
            exitUnlocked = true;

            if (exitBlocker != null)
                exitBlocker.SetActive(false);

            Debug.Log("BOTH VALVES CLOSED - EXIT UNLOCKED!");
        }
    }
}
