using System.Collections;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Stats")]
    public int vida = 100;

    [Header("Movimiento normal")]
    public float speed = 5f;
    public bool puedeMoverse = true;

    [Header("Dash")]
    public float dashForce = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.5f;
    private bool puedeHacerDash = true;
    private bool enDash = false;

    [Header("Salto")]
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public bool isGrounded;
    private bool hasJumped = false; 

    [Header("Dash por doble tecla")]
    public float doubleTapTime = 0.25f;
    private float lastTapTimeLeft = -1f;
    private float lastTapTimeRight = -1f;

    [Header("Agacharse")]
    public float crouchHeightMultiplier = 0.5f;
    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;
    private BoxCollider2D playerCollider;
    private bool isCrouching = false;

    private Rigidbody2D playerRb;
    private Vector2 movementInput;

    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<BoxCollider2D>();

        originalColliderSize = playerCollider.size;
        originalColliderOffset = playerCollider.offset;
    }

    void Update()
    {
        if (!enDash)
        {
            movementInput.x = Input.GetAxisRaw("Horizontal");
            movementInput.y = Input.GetAxisRaw("Vertical");
            movementInput = movementInput.normalized;
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            Crouch();
        }
        else if (isCrouching)
        {
            StandUp();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded && !hasJumped)
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (Time.time - lastTapTimeLeft < doubleTapTime && puedeHacerDash)
            {
                StartCoroutine(Dash(Vector2.left));
            }
            lastTapTimeLeft = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (Time.time - lastTapTimeRight < doubleTapTime && puedeHacerDash)
            {
                StartCoroutine(Dash(Vector2.right));
            }
            lastTapTimeRight = Time.time;
        }
    }

    void Crouch()
    {
        if (!isCrouching)
        {
            playerCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y * crouchHeightMultiplier);
            playerCollider.offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y * crouchHeightMultiplier);
            isCrouching = true;
            puedeMoverse = false;
            
        }
    }

    void StandUp()
    {
        playerCollider.size = originalColliderSize;
        playerCollider.offset = originalColliderOffset;
        isCrouching = false;
        puedeMoverse = true;
    }


    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && playerRb.linearVelocity.y <= 0f)
        {
            hasJumped = false;
        }

        if (puedeMoverse && !enDash)
        {
            playerRb.linearVelocity = new Vector2(movementInput.x * speed, playerRb.linearVelocity.y);
        }
        else if (!enDash)
        {
            playerRb.linearVelocity = new Vector2(0, playerRb.linearVelocity.y);
        }
    }

    void Jump()
    {
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, jumpForce);
        hasJumped = true;
    }

    IEnumerator Dash(Vector2 dashDirection)
    {
        puedeHacerDash = false;
        enDash = true;
        puedeMoverse = false;

        if (dashDirection == Vector2.zero)
            dashDirection = transform.right;

        float dashSpeed = dashForce;
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                playerRb.position,
                dashDirection,
                dashSpeed * Time.fixedDeltaTime,
                LayerMask.GetMask("Wall")
            );

            if (hit.collider != null)
            {
                break;
            }

            playerRb.MovePosition(playerRb.position + dashDirection * dashSpeed * Time.fixedDeltaTime);

            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        enDash = false;
        puedeMoverse = true;

        yield return new WaitForSeconds(dashCooldown);
        puedeHacerDash = true;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
