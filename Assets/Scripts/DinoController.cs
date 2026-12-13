using UnityEngine;
using UnityEngine.InputSystem;

public class DinoController : MonoBehaviour
{
    [Header("Настройка прыжка")]
    public float jumpForce = 16f;

    private Rigidbody2D rb;
    private DinoControls controls;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new DinoControls();

        controls.Gameplay.Jump.performed += ctx => TryJump();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void TryJump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
