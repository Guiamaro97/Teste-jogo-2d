using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class MageController2D : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6.5f;
    public float jumpForce = 14f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.25f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isGrounded;
    private float inputX;
    private bool isRunning;
    private float jumpLockTimer;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        if (jumpLockTimer > 0f)
            jumpLockTimer -= Time.deltaTime;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            SetVelocityY(jumpForce);
            anim.SetTrigger(JumpHash);
            jumpLockTimer = 0.15f;
        }

        if (Mathf.Abs(inputX) > 0.05f)
            sr.flipX = inputX < 0f;

        bool animGrounded = isGrounded && jumpLockTimer <= 0f;
        anim.SetFloat(SpeedHash, Mathf.Abs(GetVelocityX()));
        anim.SetFloat(VerticalSpeedHash, GetVelocityY());
        anim.SetBool(GroundedHash, animGrounded);
    }

    void FixedUpdate()
    {
        float targetSpeed = isRunning ? runSpeed : walkSpeed;
        SetVelocityX(inputX * targetSpeed);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }

    float GetVelocityX()
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity.x;
#else
        return rb.velocity.x;
#endif
    }

    float GetVelocityY()
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity.y;
#else
        return rb.velocity.y;
#endif
    }

    void SetVelocityX(float vx)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
#else
        rb.velocity = new Vector2(vx, rb.velocity.y);
#endif
    }

    void SetVelocityY(float vy)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, vy);
#else
        rb.velocity = new Vector2(rb.velocity.x, vy);
#endif
    }
}