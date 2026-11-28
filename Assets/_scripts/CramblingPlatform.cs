using System.Collections;
using UnityEngine;
using static AudioManager;

[RequireComponent(typeof(Collider2D))]
public class CrumblingPlatform : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float crumbleDelay = 0.75f;     
    [SerializeField] private float respawnTime = 3f;         

    [Header("Shake")]
    [SerializeField] private float shakeAmplitude = 0.05f;

    [Header("Rider Detection")]
    [SerializeField] private float topTolerance = 0.1f;      

    private Collider2D platformCollider;
    private SpriteRenderer spriteRenderer;
    private Transform visual;
    private Vector3 visualStartLocalPosition;
    private bool triggered;

    private void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        visual = spriteRenderer != null ? spriteRenderer.transform : transform;
        visualStartLocalPosition = visual.localPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;
        if (!collision.gameObject.TryGetComponent(out PlayerController2D _)) return;

        if (collision.collider.bounds.min.y < platformCollider.bounds.max.y - topTolerance) return;

        StartCoroutine(CrumbleRoutine());
    }

    private IEnumerator CrumbleRoutine()
    {
        triggered = true;
        AudioManager.PlayEffect(Sfx.Crumble);

        float t = 0f;
        while (t < crumbleDelay)
        {
            visual.localPosition = visualStartLocalPosition + (Vector3)(Random.insideUnitCircle * shakeAmplitude);
            t += Time.deltaTime;
            yield return null;
        }
        visual.localPosition = visualStartLocalPosition;

        SetSolid(false);
        yield return new WaitForSeconds(respawnTime);

        SetSolid(true);
        triggered = false;
    }

    private void SetSolid(bool solid)
    {
        platformCollider.enabled = solid;
        if (spriteRenderer != null) spriteRenderer.enabled = solid;
    }
}