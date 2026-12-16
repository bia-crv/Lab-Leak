using UnityEngine;

// Level 3 - Room 3: opens the reactor door when Bolt has all the fuses.
// Put this on the SecurityDoor (it uses DoorOpening).
[RequireComponent(typeof(DoorOpening))]
public class FuseGate : MonoBehaviour
{
    [SerializeField] private int requiredFuses = FuseCounter.TotalFuses;
    [SerializeField] private ColorSequenceManager messageDisplay;

    private DoorOpening door;
    private bool opened = false;

    private void Awake()
    {
        door = GetComponent<DoorOpening>();
    }

    private void Update()
    {
        if (opened || FuseCounter.Count < requiredFuses)
            return;

        opened = true;
        door.OpenDoor();

        if (messageDisplay != null)
        {
            messageDisplay.ShowMessage(
                "<color=#FFD23F>ALL FUSES COLLECTED</color>\n" +
                "REACTOR DOOR OPEN",
                3f
            );
        }

        Debug.Log("ALL FUSES COLLECTED - REACTOR DOOR OPEN");
    }
}
