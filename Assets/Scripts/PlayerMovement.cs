
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    // Guarda a última direção em que o Bolt olhou
    private Vector2 lastDirection = Vector2.down;

    // Permite que o CrateInteraction consulte a direção
    public Vector2 LastDirection => lastDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        movement = Vector2.zero;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed ||
                keyboard.upArrowKey.isPressed)
            {
                movement = Vector2.up;
            }
            else if (keyboard.sKey.isPressed ||
                     keyboard.downArrowKey.isPressed)
            {
                movement = Vector2.down;
            }
            else if (keyboard.aKey.isPressed ||
                     keyboard.leftArrowKey.isPressed)
            {
                movement = Vector2.left;
            }
            else if (keyboard.dKey.isPressed ||
                     keyboard.rightArrowKey.isPressed)
            {
                movement = Vector2.right;
            }
        }

        // Atualiza a última direção somente quando Bolt se move
        if (movement != Vector2.zero)
        {
            lastDirection = movement;
        }

        // Controla as animações de caminhada
        if (animator != null && animator.enabled)
        {
            animator.SetBool("IsWalkingDown", movement == Vector2.down);
            animator.SetBool("IsWalkingUp", movement == Vector2.up);
            animator.SetBool("IsWalkingLeft", movement == Vector2.left);
            animator.SetBool("IsWalkingRight", movement == Vector2.right);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }
}
