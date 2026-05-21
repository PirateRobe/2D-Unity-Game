using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpPower = 12f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    [Header("Ice Settings")]
    [SerializeField] private float acceleration = 30f;          // normal acceleration
    [SerializeField] private float iceAcceleration = 15f;       // lower = harder to change direction on ice
    [SerializeField] private float normalDeceleration = 25f;    // stopping power on normal ground
    [SerializeField] private float iceDeceleration = 0.5f;      // VERY low = slides forever

    [Header("Audio")]
    public AudioClip jumpSound;
    public AudioClip damageSound;
    public AudioClip footstepSound;

    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;

    private readonly float baseScale = 3f;
    private float originalSpeed;

    // Speed modifiers (mud)
    private float currentSpeedMultiplier = 1f;
    private int slowTriggerCount = 0;

    // Ice effect
    private float currentSlipFactor = 1f;   // 1 = normal, 0 = full ice
    private int iceTriggerCount = 0;

    // Ground/wall check
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private float wallCheckDistance = 0.1f;

    // Audio footstep timer
    private float footstepTimer = 0f;
    [SerializeField] private float footstepInterval = 0.35f; // seconds between steps

    // Audio source
    private AudioSource audioSource;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        originalSpeed = speed;
        body.gravityScale = 7f;
        body.linearDamping = 0f;

        // Get or add AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0; // 2D sound
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        // Flip sprite
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(baseScale, baseScale, 1);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-baseScale, baseScale, 1);

        anim.SetBool("Run", horizontalInput != 0);
        anim.SetBool("ground", isGrounded());

        // Footstep sound while running on ground
        if (isGrounded() && Mathf.Abs(horizontalInput) > 0.1f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                PlaySound(footstepSound);
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f; // reset when not running
        }

        // Wall stick
        if (wallJumpCooldown > 0.2f)
        {
            if (onWall() && !isGrounded())
            {
                body.gravityScale = 0;
                body.linearVelocity = Vector2.zero;
            }
            else
                body.gravityScale = 7;
        }
        else
        {
            wallJumpCooldown += Time.deltaTime;
            body.gravityScale = 7;
        }

        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space))
            Jump();
    }

    private void FixedUpdate()
    {
        // Determine effective acceleration & deceleration based on ice state
        bool onIce = currentSlipFactor < 1f;
        float effectiveAccel = onIce ? iceAcceleration : acceleration;
        float effectiveDecel = onIce ? iceDeceleration : normalDeceleration;

        float targetSpeed = horizontalInput * speed * currentSpeedMultiplier;

        // Choose acceleration or deceleration
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? effectiveAccel : effectiveDecel;

        // Smooth movement
        float speedDiff = targetSpeed - body.linearVelocity.x;
        float movement = speedDiff * accelRate * Time.fixedDeltaTime;

        body.linearVelocity = new Vector2(body.linearVelocity.x + movement, body.linearVelocity.y);
    }

    private void Jump()
    {
        if (isGrounded())
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
            anim.SetTrigger("jump");
            PlaySound(jumpSound);
            return;
        }

        if (onWall() && !isGrounded())
        {
            float wallDirection = Mathf.Sign(transform.localScale.x);

            if (horizontalInput == 0)
            {
                body.linearVelocity = new Vector2(-wallDirection * 10, 0);
                transform.localScale = new Vector3(-wallDirection * baseScale, baseScale, 1);
            }
            else
            {
                body.linearVelocity = new Vector2(-wallDirection * 3, 6);
            }

            wallJumpCooldown = 0;
            PlaySound(jumpSound); // optional – play same jump sound for wall jumps
        }
    }

    private bool isGrounded()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );
        return hit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center,
            boxCollider.bounds.size,
            0f,
            new Vector2(transform.localScale.x, 0),
            wallCheckDistance,
            wallLayer
        );
        return hit.collider != null;
    }

    public bool canAttack() => horizontalInput == 0 && isGrounded() && !onWall();

    // Mud Slow
    public void ApplySpeedModifier(float multiplier)
    {
        slowTriggerCount++;
        currentSpeedMultiplier = multiplier;
    }

    public void RemoveSpeedModifier()
    {
        slowTriggerCount--;
        if (slowTriggerCount <= 0)
        {
            slowTriggerCount = 0;
            currentSpeedMultiplier = 1f;
        }
    }

    // Ice Effect
    public void ApplyIceEffect(float slipFactor)
    {
        iceTriggerCount++;
        currentSlipFactor = slipFactor;
    }

    public void RemoveIceEffect()
    {
        iceTriggerCount--;
        if (iceTriggerCount <= 0)
        {
            iceTriggerCount = 0;
            currentSlipFactor = 1f;
        }
    }

    // Damage method (call this from enemies/hazards)
    public void TakeDamage(int damageAmount)
    {
        // Add your health logic here
        // e.g., currentHealth -= damageAmount;
        PlaySound(damageSound);
        // Optional: play hurt animation, knockback, etc.
    }

    // Play sound effect through the AudioSource
    public void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}