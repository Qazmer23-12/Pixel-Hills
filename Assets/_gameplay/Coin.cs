using System.Collections;
using UnityEngine;
using static AudioManager;

[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    [Header("Value")]
    [SerializeField] private int value = 1;

    [Header("Idle Animation")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private float framesPerSecond = 8f;

    [Header("Collect Effect")]
    [SerializeField] private GameObject collectVfxPrefab;
    [SerializeField] private float collectDuration = 0.25f;
    [SerializeField] private float collectRiseHeight = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private float timeOffset;
    private bool collected;

    private void Reset()
    {
           GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        timeOffset = Random.value * 10f;
    }

    private void Update()
    {
        if(collected || spriteRenderer == null || idleFrames == null || idleFrames.Length < 2) return;

        int index = (int)((Time.time + timeOffset) * framesPerSecond) % idleFrames.Length;
        spriteRenderer.sprite = idleFrames[index];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(collected) return;
        if(other.GetComponentInParent<PlayerController2D>() == null) return;

        collected = true;
        col.enabled = false;

        if(LevelStats.Instance != null)
            LevelStats.Instance.AddCoin(value);

        AudioManager.PlayEffect(Sfx.Coin);      

        if (collectVfxPrefab != null)
            Instantiate(collectVfxPrefab, transform.position, Quaternion.identity);

        StartCoroutine(CollectRoutine());
    }

    private IEnumerator CollectRoutine()
    {
        Vector3 start = transform.position;
        Color color = spriteRenderer != null ? spriteRenderer.color : Color.white;
        float t = 0f;

        while(t < collectDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / collectDuration);

            transform.position = start + Vector3.up * (collectRiseHeight * k);
            if(spriteRenderer != null)
                spriteRenderer.color = new Color(color.r, color.g, color.b, 1f - k);

            yield return null;
        }

        Destroy(gameObject);
    }
}
