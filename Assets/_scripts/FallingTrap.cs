using System.Collections;
using UnityEngine;
using static AudioManager;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FallingTrap : MonoBehaviour
{
    [Header("Fall")]
    [SerializeField] private float warningTime = 0.4f;
    [SerializeField] private float shakeAmplitude = 0.05f;
    [SerializeField] private float gravityScale = 3f;

    [Header("After Landing")]
    [SerializeField] private bool respawn = true;
    [SerializeField] private float lingerTime = 0.5f;      
    [SerializeField] private float respawnTime = 3f;        

    [Header("Damage")]
    [SerializeField] private int damage = HealthSystem.HalfHeart;

    private enum State { Waiting, Warning, Falling, Landed }

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    private Transform visual;
    private Vector3 visualStartLocalPosition;
    private Vector2 startPosition;
    private State state = State.Waiting;
    private float fallTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null && spriteRenderer.transform != transform)
        {
            visual = spriteRenderer.transform;
            visualStartLocalPosition = visual.localPosition;
        }

        startPosition = rb.position;
        rb.freezeRotation = true;

        ResetTrap();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (state != State.Waiting) return;
        if (other.GetComponentInParent<PlayerController2D>() == null) return;

        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        state = State.Warning;
        AudioManager.PlayEffect(Sfx.Trap);
        float t = 0f;
        while (t < warningTime)
        {
            if (visual != null)
                visual.localPosition = visualStartLocalPosition + (Vector3)(Random.insideUnitCircle * shakeAmplitude);

            t += Time.deltaTime;
            yield return null;
        }

        if (visual != null) visual.localPosition = visualStartLocalPosition;

        state = State.Falling;
        fallTimer = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScale;
    }

    private void FixedUpdate()
    {
        if (state != State.Falling) return;

        fallTimer += Time.fixedDeltaTime;
        bool fellEnough = startPosition.y - rb.position.y > 0.3f;

        if (fallTimer > 0.1f && fellEnough && rb.linearVelocity.magnitude < 0.1f)
            StartCoroutine(LandRoutine());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state != State.Falling) return;

        if (collision.gameObject.TryGetComponent(out HealthSystem health))
        {
            health.TakeDamage(damage, transform.position);
            StartCoroutine(LandRoutine());
        }
    }

    private IEnumerator LandRoutine()
    {
        state = State.Landed;

        // Stop and stop blocking the way
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        yield return new WaitForSeconds(lingerTime);

        if (!respawn)
        {
            Destroy(gameObject);
            yield break;
        }

        SetVisible(false);
        yield return new WaitForSeconds(respawnTime);

        ResetTrap();
    }

    private void ResetTrap()
    {
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = startPosition;

        col.enabled = true;
        SetVisible(true);
        state = State.Waiting;
    }

    private void SetVisible(bool visible)
    {
        if (spriteRenderer != null) spriteRenderer.enabled = visible;
    }
}