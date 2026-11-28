using System.ComponentModel;
using UnityEngine;
using static AudioManager;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyAI : MonoBehaviour
{
    public enum PatrolMode
    {
        BetweenPoints,
        EdgesandWalls
    }

    [Header("Patrol")]
    [SerializeField] private PatrolMode patrolMode = PatrolMode.BetweenPoints;
    [SerializeField] private Transform pointsA;
    [SerializeField] private Transform pointsB;
    [SerializeField] private float patrolSpeed = 1.5f;
    [SerializeField] private float waitAtTurn = 0.5f;

    [Header("Chase")]
    [SerializeField] private bool canChase = false;
    [SerializeField] private float chaseSpeed = 3f;

    [Header("Checks")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float edgeCheckDistance = 0.4f;
    [SerializeField] private float wallCheckDistance = 0.1f;

    [Header("Hop")]
    [SerializeField] private float hopForce = 0f;
    [SerializeField] private float hopInterval = 1.5f;

    [Header("Contact Damage")]
    [SerializeField] private int contactDamage = HealthSystem.HalfHeart;

    [Header("Stomp")]
    [SerializeField] private bool canBeStomped = true;      
    [SerializeField] private float stompBounce = 9f;
    [SerializeField] private float stompTolerance = 0.25f;  

    [Header("Visuals")]
    [SerializeField] private bool spriteFaceRight = true;
    [SerializeField] private SpriteFrameAnimator frameAnimator;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;

    private int direction = -1;
    private float leftX, rightX;
    private float waitTimer;
    private float hopTimer;
    private bool isGrounded;
    private Transform target;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (frameAnimator == null)
            frameAnimator = GetComponentInChildren<SpriteFrameAnimator>();

        rb.freezeRotation = true;
        hopTimer = hopInterval;

        if (patrolMode == PatrolMode.BetweenPoints)
        {
            if (pointsA == null || pointsB == null)
            {
                Debug.LogWarning($"EnemyAI '{name}': assign Point A and Point B. Using Edges and Walls instead.", this);

                patrolMode = PatrolMode.EdgesandWalls;
            }
            else
            {
                leftX = Mathf.Min(pointsA.position.x, pointsB.position.x);
                rightX = Mathf.Max(pointsA.position.x, pointsB.position.x);
            }
        }
    }

    private void FixedUpdate()
    {
        Bounds b = col.bounds;
        isGrounded = Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.02f), Vector2.down, 0.1f, groundLayer);

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            SetHorizontalVelocity(0f);
            UpdateVisuals(false);
            return;
        }

        bool chasing = canChase && target != null;

        if (chasing)
        {
            float dx = target.position.x - rb.position.x;
            if (Mathf.Abs(dx) > 0.05f) direction = dx > 0f ? 1 : -1;
        }
        else if (patrolMode == PatrolMode.BetweenPoints)
        {
            if (direction > 0 && rb.position.x >= rightX) { TurnandWait(-1); return; }
            if (direction < 0 && rb.position.x <= leftX) { TurnandWait(1); return; }
        }

        bool blocked = WallAhead(b);
        if (!blocked && isGrounded && (chasing || patrolMode == PatrolMode.EdgesandWalls))
            blocked = NoGroundAhead(b);

        if (blocked)
        {
            if (chasing)
            {
                SetHorizontalVelocity(0f);
                UpdateVisuals(false);
            }
            else
            {
                TurnandWait(-direction);
            }
            return;
        }

        float speed = chasing ? chaseSpeed : patrolSpeed;
        SetHorizontalVelocity(direction * speed);
        HandleHop();
        UpdateVisuals(true);
    }

    private bool WallAhead(Bounds b)
    {
        Vector2 origin = new Vector2(b.center.x, b.center.y);
        float distance = b.extents.x + wallCheckDistance;
        return Physics2D.Raycast(origin, Vector2.right * direction, distance, groundLayer);
    }

    private bool NoGroundAhead(Bounds b)
    {
        Vector2 origin = new Vector2(b.center.x + direction * (b.extents.x + 0.05f), b.min.y + 0.1f);
        return !Physics2D.Raycast(origin, Vector2.down, edgeCheckDistance, groundLayer);
    }

    private void TurnandWait(int newDirection)
    {
        direction = newDirection;
        waitTimer = waitAtTurn;
        SetHorizontalVelocity(0f);
        UpdateVisuals(false);
    }

    private void HandleHop()
    {
        if(hopForce <= 0f || !isGrounded) return;

        hopTimer -= Time.fixedDeltaTime;
        if(hopTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, hopForce);
            hopTimer = hopInterval;
        }
    }

    private void SetHorizontalVelocity(float x)
    {
       rb.linearVelocity = new Vector2(x, rb.linearVelocity.y);
    }

    private void UpdateVisuals(bool moving)
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = spriteFaceRight ? direction < 0 : direction > 0;

        if (frameAnimator == null) return;

        string clip = !isGrounded ? "Jump" : (moving ? "Run" : "Idle");
        if(!frameAnimator.HasClip(clip)) clip = "Run";
        frameAnimator.Play(clip);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!canChase) return;

        var player = other.GetComponentInParent<PlayerController2D>();
        if(player != null) target = player.transform;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerController2D>();
        if(player != null && target == player.transform) target = null;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamage(collision);
    }

    private void TryDamage(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.TryGetComponent(out PlayerController2D player) && IsStomp(collision))
        {
            Stomp(player);
            return;
        }

        if (contactDamage <= 0) return;

        if (collision.gameObject.TryGetComponent(out HealthSystem health))
            health.TakeDamage(contactDamage, transform.position);
    }

    private bool IsStomp(Collision2D collision)
    {
        if (!canBeStomped) return false;

        Collider2D playerCol = collision.collider;            
        Rigidbody2D playerBody = playerCol.attachedRigidbody;

        bool feetAbove = playerCol.bounds.min.y >= col.bounds.max.y - stompTolerance;
        bool notRising = playerBody != null && playerBody.linearVelocity.y <= 0.5f;
        return feetAbove && notRising;
    }

    private void Stomp(PlayerController2D player)
    {
        isDead = true;
        player.Bounce(stompBounce);
        AudioManager.PlayEffect(Sfx.Hurt);

        col.enabled = false;
        if (spriteRenderer != null) spriteRenderer.flipY = true;
        rb.linearVelocity = new Vector2(0f, 5f);
        enabled = false;                   
        Destroy(gameObject, 2f);
    }
    private void OnDrawGizmosSelected()
    {
        if(pointsA == null || pointsB == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(pointsA.position, pointsB.position);
        Gizmos.DrawWireSphere(pointsA.position, 0.15f);
        Gizmos.DrawWireSphere(pointsB.position, 0.15f);
    }
}