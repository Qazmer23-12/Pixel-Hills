using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FallZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;   
        Rigidbody2D body = other.attachedRigidbody;
        if (body == null) return;

        if (body.TryGetComponent(out HealthSystem health))
        {
            health.Kill();
        }
        else if (body.TryGetComponent(out EnemyAI _))
        {
            Destroy(body.gameObject);
        }
    }
}