using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TrapController : MonoBehaviour
{
    [SerializeField] private int damage = HealthSystem.HalfHeart;

    [Header("Forgiveness")]
    [SerializeField] private float minOverlapX = 0.25f;   
    [SerializeField] private float minOverlapY = 0.1f;    

    private Collider2D trapCollider;

    private void Awake()
    {
        trapCollider = GetComponent<Collider2D>();
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if(body == null) return;

        Bounds p = other.bounds;
        Bounds t = trapCollider.bounds;
        float overlapX = Mathf.Min(p.max.x, t.max.x) - Mathf.Max(p.min.x, t.min.x);
        float overlapY = Mathf.Min(p.max.y, t.max.y) - Mathf.Max(p.min.y, t.min.y);
        if (overlapX < Mathf.Min(minOverlapX, t.size.x * 0.5f) ||
            overlapY < Mathf.Min(minOverlapY, t.size.y * 0.5f)) return;

        if (body.TryGetComponent(out HealthSystem health))
            health.TakeDamage(damage, transform.position);
    }
}
