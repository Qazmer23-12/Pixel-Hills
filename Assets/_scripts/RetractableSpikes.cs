using System.Collections;
using UnityEngine;
using static AudioManager;

[RequireComponent(typeof(Collider2D))]
public class RetractableSpikes : MonoBehaviour
{
    [Header("Timing (seconds)")]
    [SerializeField] private float startDelay = 0f;        
    [SerializeField] private float hiddenTime = 2f;
    [SerializeField] private float warningTime = 0.5f;
    [SerializeField] private float extendedTime = 1.5f;
    [SerializeField] private float moveTime = 0.15f;

    [Header("Movement")]
    [SerializeField] private Transform spikes;            
    [SerializeField] private Vector2 hideOffset = new Vector2(0f, -0.6f);   
    [SerializeField] private float shakeAmplitude = 0.03f;

    private Collider2D damageCollider;
    private Vector3 extendedLocalPosition;
    private Vector3 hiddenLocalPosition;

    private void Awake()
    {
        damageCollider = GetComponent<Collider2D>();

        if (spikes == null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null) spikes = sr.transform;
        }

        if (spikes == null)
        {
            Debug.LogWarning($"RetractableSpikes '{name}': assign the Spikes child object.", this);
            enabled = false;
            return;
        }

        extendedLocalPosition = spikes.localPosition;
        hiddenLocalPosition = extendedLocalPosition + (Vector3)hideOffset;
    }

    private void OnEnable()
    {
        if (spikes != null)
            StartCoroutine(Cycle());
    }

    private IEnumerator Cycle()
    {
        SetHidden();
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            SetHidden();
            yield return new WaitForSeconds(hiddenTime);

            float t = 0f;
            while (t < warningTime)
            {
                spikes.localPosition = hiddenLocalPosition + (Vector3)(Random.insideUnitCircle * shakeAmplitude);
                t += Time.deltaTime;
                yield return null;
            }

            damageCollider.enabled = true;
            AudioManager.PlayEffect(Sfx.Trap);
            yield return Slide(hiddenLocalPosition, extendedLocalPosition);
            yield return new WaitForSeconds(extendedTime);

            damageCollider.enabled = false;
            yield return Slide(extendedLocalPosition, hiddenLocalPosition);
        }
    }

    private void SetHidden()
    {
        spikes.localPosition = hiddenLocalPosition;
        damageCollider.enabled = false;
    }

    private IEnumerator Slide(Vector3 from, Vector3 to)
    {
        float t = 0f;
        while (t < moveTime)
        {
            t += Time.deltaTime;
            spikes.localPosition = Vector3.Lerp(from, to, Mathf.Clamp01(t / moveTime));
            yield return null;
        }

        spikes.localPosition = to;
    }
}