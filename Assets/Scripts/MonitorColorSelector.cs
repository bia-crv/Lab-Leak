
using UnityEngine;
using UnityEngine.InputSystem;

public class MonitorColorSelector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private SpriteRenderer colorIndicator;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1.2f;

    private int selectedColor = -1;

    // -1 = No color
    //  0 = Blue
    //  1 = Red
    //  2 = Green
    public int SelectedColor => selectedColor;

    private void Update()
    {
        if (player == null || colorIndicator == null)
            return;

        if (Keyboard.current == null)
            return;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        if (distance > interactionDistance)
            return;

        // Detect the E key using the new Input System
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            selectedColor = (selectedColor + 1) % 3;
            ChangeColor();
        }
    }

    private void ChangeColor()
    {
        switch (selectedColor)
        {
            case 0:
                colorIndicator.color =
                    new Color32(41, 120, 237, 255);
                break;

            case 1:
                colorIndicator.color =
                    new Color32(255, 48, 48, 255);
                break;

            case 2:
                colorIndicator.color =
                    new Color32(41, 186, 82, 255);
                break;
        }
    }
}
