using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MovingPlatform : MonoBehaviour
{
    public enum PathMode
    {
        PingPong,  
        Loop        
    }

    [Header("Path")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private PathMode pathMode = PathMode.PingPong;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTime = 0.5f;          

    [Header("Rider Detection")]
    [SerializeField] private float topTolerance = 0.1f;      

    private Rigidbody2D rb;
    private Collider2D platformCollider;
    private Vector2[] points;
    private int targetIndex;
    private int direction = 1;
    private float waitTimer;
    private Vector2 lastPosition;

    private void Reset()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        platformCollider = GetComponent<Collider2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        lastPosition = rb.position;

        if (waypoints == null || waypoints.Length < 2)
        {
            Debug.LogWarning($"MovingPlatform '{name}': assign at least 2 waypoints.", this);
            enabled = false;
            return;
        }

        points = new Vector2[waypoints.Length];
        for (int i = 0; i < waypoints.Length; i++)
            points[i] = waypoints[i].position;

        targetIndex = 0;   
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        Vector2 delta = rb.position - lastPosition;
        lastPosition = rb.position;
        if (delta.x != 0f) CarryRiders(delta.x);

        if (waitTimer > 0f)
        {
            waitTimer -= dt;
            return;
        }

        Vector2 target = points[targetIndex];
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * dt);
        rb.MovePosition(next);

        if ((next - target).sqrMagnitude < 0.0001f)
        {
            waitTimer = waitTime;
            AdvanceTarget();
        }
    }

    private void AdvanceTarget()
    {
        if (pathMode == PathMode.Loop)
        {
            targetIndex = (targetIndex + 1) % points.Length;
            return;
        }

        int next = targetIndex + direction;
        if (next < 0 || next >= points.Length)
            direction = -direction;
        targetIndex += direction;
    }

    private void CarryRiders(float deltaX)
    {
        Bounds b = platformCollider.bounds;
        Vector2 center = new Vector2(b.center.x, b.max.y + 0.1f);
        Vector2 size = new Vector2(b.size.x, 0.2f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            Rigidbody2D body = hit.attachedRigidbody;
            if (body == null || body == rb) continue;
            if (!body.TryGetComponent(out PlayerController2D _)) continue;

            if (hit.bounds.min.y < b.max.y - topTolerance) continue;

            body.position += new Vector2(deltaX, 0f);
        }
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;

            Gizmos.DrawWireSphere(waypoints[i].position, 0.15f);

            if (i > 0 && waypoints[i - 1] != null)
                Gizmos.DrawLine(waypoints[i - 1].position, waypoints[i].position);
        }

        if (pathMode == PathMode.Loop && waypoints.Length > 2 &&
            waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
        {
            Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
        }
    }
}