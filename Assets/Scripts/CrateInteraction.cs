
using UnityEngine;
using UnityEngine.InputSystem;

public class CrateInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float grabDistance = 0.9f;
    [SerializeField] private Transform boxHoldPoint;
    [SerializeField] private float extraSpace = 0.05f;

    [Header("Bolt Push Sprites")]
    [SerializeField] private Sprite pushUp;
    [SerializeField] private Sprite pushDown;
    [SerializeField] private Sprite pushLeft;
    [SerializeField] private Sprite pushRight;

    private FixedJoint2D grabJoint;
    private Rigidbody2D grabbedCrate;

    private Collider2D playerCollider;
    private Collider2D crateCollider;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

        if (boxHoldPoint == null)
        {
            boxHoldPoint = transform.Find("BoxHoldPoint");
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        // Press E to grab or release the crate
        if (keyboard.eKey.wasPressedThisFrame)
        {
            if (grabbedCrate != null)
            {
                ReleaseCrate();
            }
            else
            {
                GrabCrate();
            }
        }

        // Update Bolt's sprite while holding the crate
        if (grabbedCrate != null)
        {
            UpdateHoldingSprite();
        }
    }

    private void FixedUpdate()
    {
        if (grabbedCrate != null && grabJoint != null)
        {
            UpdateHoldPoint();
        }
    }

    private void GrabCrate()
    {
        if (boxHoldPoint == null || playerCollider == null)
        {
            Debug.LogError("Set up the BoxHoldPoint on the Player.");
            return;
        }

        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                transform.position,
                grabDistance
            );

        foreach (Collider2D obj in nearbyObjects)
        {
            if (!obj.CompareTag("Crate"))
                continue;

            Rigidbody2D crateBody = obj.attachedRigidbody;

            if (crateBody == null)
                continue;

            grabbedCrate = crateBody;
            crateCollider = obj;

            // Allow the crate to move
            grabbedCrate.bodyType = RigidbodyType2D.Dynamic;
            grabbedCrate.linearVelocity = Vector2.zero;
            grabbedCrate.angularVelocity = 0f;

            // Connect the crate to Bolt
            grabJoint = gameObject.AddComponent<FixedJoint2D>();

            grabJoint.autoConfigureConnectedAnchor = false;
            grabJoint.connectedBody = grabbedCrate;

            grabJoint.connectedAnchor =
                grabbedCrate.transform.InverseTransformPoint(
                    crateCollider.bounds.center
                );

            grabJoint.enableCollision = false;

            UpdateHoldPoint();

            // Disable normal walking animations
            if (animator != null)
            {
                animator.enabled = false;
            }

            UpdateHoldingSprite();

            Debug.Log("Bolt grabbed the crate!");
            return;
        }
    }

    private void UpdateHoldPoint()
    {
        if (boxHoldPoint == null ||
            playerMovement == null ||
            crateCollider == null ||
            playerCollider == null)
            return;

        // Direction Bolt is facing
        Vector2 direction = playerMovement.LastDirection;

        // Direction where the crate should be placed
        Vector2 holdDirection = direction;

        // Keep crate to Bolt's right side when
        // moving up or down
        if (direction == Vector2.up ||
            direction == Vector2.down)
        {
            holdDirection = Vector2.right;
        }

        float distance;

        // Calculate distance based on colliders
        if (Mathf.Abs(holdDirection.x) > 0f)
        {
            distance =
                playerCollider.bounds.extents.x +
                crateCollider.bounds.extents.x +
                extraSpace;
        }
        else
        {
            distance =
                playerCollider.bounds.extents.y +
                crateCollider.bounds.extents.y +
                extraSpace;
        }

        // Position the holding point beside Bolt
        Vector2 targetPosition =
            (Vector2)transform.position +
            holdDirection * distance;

        boxHoldPoint.position = targetPosition;

        // Update the physics connection point
        if (grabJoint != null)
        {
            grabJoint.anchor =
                transform.InverseTransformPoint(
                    boxHoldPoint.position
                );
        }
    }

    private void ReleaseCrate()
    {
        // Disconnect the crate
        if (grabJoint != null)
        {
            Destroy(grabJoint);
            grabJoint = null;
        }

        if (grabbedCrate != null)
        {
            grabbedCrate.linearVelocity = Vector2.zero;
            grabbedCrate.angularVelocity = 0f;

            // Prevent pushing without holding
            grabbedCrate.bodyType = RigidbodyType2D.Kinematic;

            grabbedCrate = null;
        }

        crateCollider = null;

        // Restore walking animations
        if (animator != null)
        {
            animator.enabled = true;
        }

        Debug.Log("Bolt released the crate!");
    }

    private void UpdateHoldingSprite()
    {
        if (spriteRenderer == null || playerMovement == null)
            return;

        Vector2 direction = playerMovement.LastDirection;

        if (direction == Vector2.up && pushUp != null)
        {
            spriteRenderer.sprite = pushUp;
        }
        else if (direction == Vector2.down && pushDown != null)
        {
            spriteRenderer.sprite = pushDown;
        }
        else if (direction == Vector2.left && pushLeft != null)
        {
            spriteRenderer.sprite = pushLeft;
        }
        else if (direction == Vector2.right && pushRight != null)
        {
            spriteRenderer.sprite = pushRight;
        }
    }
}
