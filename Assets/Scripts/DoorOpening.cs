

using UnityEngine;
using System.Collections;

public class DoorOpening : MonoBehaviour
{
    [Header("Door Animation")]
    [SerializeField] private float openDistance = 0.9f;
    [SerializeField] private float openDuration = 1f;

    [Header("Security Code")]
    [SerializeField] private ColorSequenceManager colorSequenceManager;

    private Vector3 closedPosition;
    private Collider2D doorCollider;
    private SpriteRenderer doorSprite;

    private bool isOpening = false;
    private bool isOpen = false;

    private void Awake()
    {
        closedPosition = transform.position;
        doorCollider = GetComponent<Collider2D>();
        doorSprite = GetComponent<SpriteRenderer>();
    }

    public void OpenDoor()
    {
        if (isOpening || isOpen)
            return;

        StartCoroutine(AnimateDoor());
    }

    private IEnumerator AnimateDoor()
    {
        isOpening = true;

        Vector3 targetPosition =
            closedPosition + Vector3.up * openDistance;

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / openDuration);

            transform.position = Vector3.Lerp(
                closedPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        transform.position = targetPosition;

        // Remove a colisão da porta.
        if (doorCollider != null)
            doorCollider.enabled = false;

        // Esconde a porta.
        if (doorSprite != null)
            doorSprite.enabled = false;

        isOpening = false;
        isOpen = true;

        Debug.Log("Porta aberta!");

        // Mostra a sequência aleatória de três cores.
        if (colorSequenceManager != null)
        {
            colorSequenceManager.ShowSequence();
        }
    }
}
