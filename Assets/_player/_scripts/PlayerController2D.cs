using UnityEngine;
using UnityEngine.InputSystem;
using static AudioManager;


[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header ("Horizontal Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float acceleration = 70f;
    [SerializeField] private float deceleration = 90f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.8f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float airJumpForce = 9f;
    [SerializeField] private int maxJumps = 2;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float fallGravityMultiplier = 1.6f;
    [SerializeField] private float maxFallSpeed = 20f;

    [Header("Climbing")]
    [SerializeField] private float climbSpeed = 3.5f;

    [Header("Ledge Grab")]
    [SerializeField] private float maxHangTime = 3f;          
    [SerializeField] private float ledgeReach = 0.15f;        
    [SerializeField] private float ledgeGrabHeight = 0.25f;   
    [SerializeField] private float ledgeClearance = 0.2f;     
    [SerializeField] private float hangDrop = 0.1f;           

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.08f;

    public bool IsGrounded { get; private set; }
    public bool IsClimbing => isClimbing;
    public bool IsHanging => isHanging;
    public bool FacingRight { get; private set; } = true;
    public bool IsOnMovingPlatform => transform.parent != null;
    public Vector2 Velocity => rb.linearVelocity;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;

    private Vector2 moveInput;
    private bool running;
    private bool inputEnabled = true;

    private float baseGravity;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool jumpCutRequested;
    private int jumpsUsed;
    private float platformGroundBlockTimer;   

    private float knockbackTimer;

    private bool isClimbing;
    private Ladder currentLadder;
    private bool isHanging;
    private float hangTimer;
    private int ledgeDir;
    private float ledgeTopY;
    private float ledgeWallX;
    private float ledgeRegrabTimer;
    private float ladderRegrabTimer;   

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseGravity = rb.gravityScale;
    }
    private void Update()
    {
        var kb = Keyboard.current;
        if(kb == null || Time.timeScale == 0f) return;

        if (!inputEnabled) 
        {
            moveInput = Vector2.zero;
            running = false;
            return;
        }

        float x = 0f, y = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if(kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1;
        moveInput = new Vector2(x, y);

        running = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

        if(kb.spaceKey.wasPressedThisFrame) jumpBufferTimer = jumpBufferTime;
        if (kb.spaceKey.wasReleasedThisFrame) jumpCutRequested = true;
    }

    private void FixedUpdate()
    {
        CheckGround();
        UpdateTimers();
        Step();
        UpdateGravity();

        Vector2 v = rb.linearVelocity;
        if(v.y <  -maxFallSpeed)
            rb.linearVelocity = new Vector2(v.x, -maxFallSpeed);
    }

    private void Step() 
    {
        float dt = Time.fixedDeltaTime;

        if(knockbackTimer > 0f) 
        {
            knockbackTimer -= dt;
            return;
        }

        if (!inputEnabled) 
        {
            StopHanging();
            Vector2 cur = rb.linearVelocity;
            rb.linearVelocity = new Vector2(Mathf.MoveTowards(cur.x, 0f, deceleration * dt), cur.y);
            return;
        }

        if (isHanging)
        {
            HandleHanging(dt);
            return;
        }

        HandleClimbingState();

        if (isClimbing)
        {
            if(jumpBufferTimer > 0f) 
            {
                StopClimbing();
                ladderRegrabTimer = 0.5f;
                PerformJump();
                jumpsUsed = 1;
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, moveInput.y * climbSpeed);
                return;
            }
        }

        if (TryGrabLedge()) return;

        HandleHorizontal(dt);
        HandleJump();
    }

    private void CheckGround()
    {
        Bounds b = col.bounds;
        Vector2 origin = new Vector2(b.center.x, b.min.y - groundCheckDistance * 0.5f);
        Vector2 size = new Vector2(b.size.x * 0.9f, groundCheckDistance);

        Collider2D hit = Physics2D.OverlapBox(origin, size, 0f, groundLayer);
        bool touching = hit != null;

        platformGroundBlockTimer -= Time.fixedDeltaTime;
        bool onKinematic = hit != null && hit.attachedRigidbody != null &&
                           hit.attachedRigidbody.bodyType == RigidbodyType2D.Kinematic;
        bool ridingPlatform = (onKinematic || IsOnMovingPlatform) && platformGroundBlockTimer <= 0f;

        IsGrounded = touching && (rb.linearVelocity.y <= 0.1f || ridingPlatform);
    }

    private void UpdateTimers() 
    {
        jumpBufferTimer -= Time.fixedDeltaTime;
        ladderRegrabTimer -= Time.fixedDeltaTime;
        ledgeRegrabTimer -= Time.fixedDeltaTime;

        if (isClimbing || isHanging)
        {
            jumpsUsed = 0;
            coyoteTimer = 0f;
            return;
        }

        if (IsGrounded)
        {
            coyoteTimer = coyoteTime;
            jumpsUsed = 0;
        }
        else
        {
            coyoteTimer -= Time.fixedDeltaTime;
            if (coyoteTimer <= 0f && jumpsUsed == 0) jumpsUsed = 1;
        }
    }

    private void HandleHorizontal(float dt) 
    {
        float speed = running ? runSpeed : walkSpeed;
        float target = moveInput.x * speed;

        float rate = Mathf.Abs(moveInput.x) > 0.01f ? acceleration : deceleration;
        if (!IsGrounded) rate *= airControl;

        Vector2 v = rb.linearVelocity;
        v.x = Mathf.MoveTowards(v.x, target, rate * dt);
        rb.linearVelocity = v;

        if (moveInput.x > 0.01f) SetFacing(true);
        else if (moveInput.x < -0.01f) SetFacing(false);
    }

    private void HandleJump()
    {
        if(jumpBufferTimer > 0f)
        {
            if (coyoteTimer > 0f && jumpsUsed == 0)
            {
                PerformJump();
                jumpsUsed = 1;
                coyoteTimer = 0f;
            }
            else if (jumpsUsed < maxJumps)
            {
                PerformJump(airJumpForce);
                jumpsUsed++;
            }
        }

        if (jumpCutRequested)
        {
            Vector2 v = rb.linearVelocity;
            if (v.y > 0f && !isClimbing)
                rb.linearVelocity = new Vector2(v.x, v.y * jumpCutMultiplier);
            jumpCutRequested = false;
        }
    }

    private void PerformJump(float force = 0f)
    {
        AudioManager.PlayEffect(Sfx.Jump);          
        float power = force > 0f ? force : jumpForce;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, power);
        jumpBufferTimer = 0f;
        IsGrounded = false;
        platformGroundBlockTimer = 0.15f;
    }

    private void UpdateGravity()
    {
        if (isClimbing || isHanging)
            rb.gravityScale = 0f;
        else
            rb.gravityScale = rb.linearVelocity.y < 0f ? baseGravity * fallGravityMultiplier : baseGravity;
    }

    private void HandleClimbingState()
    {
        if (!isClimbing)
        {
            bool wantsToClimb = Mathf.Abs(moveInput.y) > 0.1f;
            bool ladderBelow = currentLadder != null && currentLadder.BottomY < col.bounds.min.y - 0.3f;
            bool downOnGround = IsGrounded && moveInput.y < 0f && !ladderBelow;
            bool autoGrab = currentLadder != null && !IsGrounded && ladderRegrabTimer <= 0f;   
            if (currentLadder != null && (wantsToClimb || autoGrab) && !downOnGround)
                StartClimbing();
        }
        else
        {
            if (currentLadder == null)
                StopClimbing();
            else if (IsGrounded && moveInput.y < -0.1f && currentLadder.BottomY >= col.bounds.min.y - 0.3f)
                StopClimbing();                                   
        }
    }

    private void StartClimbing()
    {
        isClimbing = true;
        rb.linearVelocity = Vector2.zero;
        rb.position = new Vector2(currentLadder.CenterX, rb.position.y); 
    }

    private void StopClimbing()
    {
        isClimbing = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Ladder ladder))
            currentLadder = ladder;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out Ladder ladder) && ladder == currentLadder)
            currentLadder = null;
    }

    
    private bool TryGrabLedge()
    {
        if (IsGrounded || isClimbing || ledgeRegrabTimer > 0f) return false;
        if (rb.linearVelocity.y > 1f) return false;              
        if (Mathf.Abs(moveInput.x) < 0.1f) return false;         

        int dir = moveInput.x > 0f ? 1 : -1;
        Bounds b = col.bounds;
        float reach = b.extents.x + ledgeReach;
        Vector2 dirV = Vector2.right * dir;

        Vector2 high = new Vector2(b.center.x, b.max.y + ledgeClearance);
        Vector2 low = new Vector2(b.center.x, b.max.y - ledgeGrabHeight);
        if (Physics2D.Raycast(high, dirV, reach, groundLayer)) return false;

        RaycastHit2D wall = Physics2D.Raycast(low, dirV, reach, groundLayer);
        if (!wall) return false;

        Vector2 downOrigin = new Vector2(wall.point.x + dir * 0.05f, b.max.y + ledgeClearance);
        RaycastHit2D top = Physics2D.Raycast(downOrigin, Vector2.down, ledgeClearance + ledgeGrabHeight + 0.1f, groundLayer);
        if (!top) return false;

        ledgeDir = dir;
        ledgeWallX = wall.point.x;
        ledgeTopY = top.point.y;
        SetFacing(dir > 0);

        float pivotDX = rb.position.x - b.center.x;
        float pivotDY = rb.position.y - b.center.y;
        rb.position = new Vector2(
            ledgeWallX - dir * (b.extents.x + 0.02f) + pivotDX,
            ledgeTopY - hangDrop - b.extents.y + pivotDY);
        rb.linearVelocity = Vector2.zero;

        isHanging = true;
        hangTimer = 0f;
        jumpBufferTimer = 0f;
        return true;
    }

    private void HandleHanging(float dt)
    {
        rb.linearVelocity = Vector2.zero;
        hangTimer += dt;

        bool timeUp = maxHangTime > 0f && hangTimer >= maxHangTime;
        bool letGo = moveInput.y < -0.5f || moveInput.x * ledgeDir < -0.5f;   
        if (timeUp || letGo)
        {
            StopHanging(0.4f);
            return;
        }

        if (jumpBufferTimer > 0f)                 
        {
            StopHanging(0.4f);
            PerformJump();
            jumpsUsed = 1;
            return;
        }

        if (moveInput.y > 0.5f) ClimbOntoLedge(); 
    }

    private void ClimbOntoLedge()
    {
        Bounds b = col.bounds;
        float pivotDX = rb.position.x - b.center.x;
        float pivotDY = rb.position.y - b.center.y;

        Vector2 center = new Vector2(
            ledgeWallX + ledgeDir * (b.extents.x + 0.05f),
            ledgeTopY + b.extents.y + 0.02f);

        if (Physics2D.OverlapBox(center, b.size * 0.9f, 0f, groundLayer) != null) return;

        rb.position = center + new Vector2(pivotDX, pivotDY);
        rb.linearVelocity = Vector2.zero;
        StopHanging(0.3f);
    }

    private void StopHanging(float regrabDelay = 0f)
    {
        if (!isHanging) return;
        isHanging = false;
        ledgeRegrabTimer = regrabDelay;
    }

    public void ApplyKnockback(Vector2 velocity, float duration)
    {
        StopClimbing();
        ladderRegrabTimer = 0.5f;
        StopHanging(0.4f);
        jumpBufferTimer = 0f;
        knockbackTimer = duration;
        rb.linearVelocity = velocity;
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        if (!enabled)
        {
            moveInput = Vector2.zero;
            running = false;
            jumpBufferTimer = 0f;
        }
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void Bounce(float force)
    {
        StopClimbing();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);
        jumpBufferTimer = 0f;
        jumpsUsed = 1;                       
        coyoteTimer = 0f;
        platformGroundBlockTimer = 0.15f;
        IsGrounded = false;
    }

    private void SetFacing(bool right)
    {
        FacingRight = right;
        if(spriteRenderer  != null) spriteRenderer.flipX = !right;
    }

    private void OnDrawGizmosSelected()
    {
        var c = GetComponent<Collider2D>();
        if(c == null) return;
        Bounds b = c.bounds;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            new Vector3(b.center.x, b.min.y - groundCheckDistance * 0.5f, 0f),
            new Vector3(b.size.x * 0.9f, groundCheckDistance, 0f));
    }
}
