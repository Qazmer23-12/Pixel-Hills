using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using static AudioManager;

[RequireComponent(typeof(PlayerController2D))]
public class HealthSystem : MonoBehaviour
{
    public const int HalfHeart = 1;
    public const int FullHeart = 2;
    public const int HalfHeartsPerHeart = 2;

    [Header("Health")]
    [SerializeField, FormerlySerializedAs("maxHealth")] private int maxHearts = 3;

    [Header("Invincibility (i-frames)")]
    [SerializeField] private float invincibilityDuration = 1.5f;
    [SerializeField] private float flashInterval = 0.1f;

    [Header("Knockback")]
    [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 6f);
    [SerializeField] private float knockbackDuration = 0.25f;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHearts * HalfHeartsPerHeart;
    public int MaxHearts => maxHearts;
    public bool IsInvincible { get; private set; }
    public bool IsDead { get; private set; }

    private PlayerController2D controller;
    private Coroutine invincibilityRoutine;

    private void Awake()
    {
        controller = GetComponent<PlayerController2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        CurrentHealth = MaxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public bool TakeDamage(int halfHearts, Vector2 sourcePosition)
    {
        if (IsDead || IsInvincible || halfHearts <= 0) return false;

        CurrentHealth = Mathf.Max(0, CurrentHealth - halfHearts);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth > 0) AudioManager.PlayEffect(Sfx.Hurt);

        if (CurrentHealth == 0)
        {
            Die();
            return true;
        }

        float dir = Mathf.Sign(transform.position.x - sourcePosition.x);
        if (dir == 0f) dir = 1f;
        controller.ApplyKnockback(new Vector2(dir * knockbackForce.x, knockbackForce.y), knockbackDuration);

        if (invincibilityRoutine != null) StopCoroutine(invincibilityRoutine);
        invincibilityRoutine = StartCoroutine(InvincibilityRoutine());
        return true;
    }

    public void Heal(int halfHearts)
    {
        if (IsDead || halfHearts <= 0) return;
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + halfHearts);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void Kill()
    {
        if (IsDead) return;

        CurrentHealth = 0;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        Die();
    }
    public void ResetHealth()
    {
        if (invincibilityRoutine != null) StopCoroutine(invincibilityRoutine);
        IsInvincible = false;
        IsDead = false;
        CurrentHealth = MaxHealth;
        SetSpriteVisible(true);
        controller.SetInputEnabled(true);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Die()
    {
        IsDead = true;
        AudioManager.PlayEffect(Sfx.Death);

        if (invincibilityRoutine != null) StopCoroutine(invincibilityRoutine);
        IsInvincible = false;
        SetSpriteVisible(true);

        controller.SetInputEnabled(false);
        controller.StopMovement();

        OnDied?.Invoke();
    }

    private IEnumerator InvincibilityRoutine()
    {
        IsInvincible = true;
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < invincibilityDuration)
        {
            visible = !visible;
            SetSpriteVisible(visible);
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        SetSpriteVisible(true);
        IsInvincible = false;
        invincibilityRoutine = null;
    }

    private void SetSpriteVisible(bool visible)
    {
        if (spriteRenderer != null) spriteRenderer.enabled = visible;
    }

    [ContextMenu("Test: -1 half heart")]
    private void TestLoseHalfHeart() => TakeDamage(HalfHeart, transform.position);

    [ContextMenu("Test: +1 half heart")]
    private void TestGainHalfHeart() => Heal(HalfHeart);
}