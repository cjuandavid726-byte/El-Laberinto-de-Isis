using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float invulnerableTime = 1f;
    [SerializeField] float knockbackForce = 6f;
    [SerializeField] float stunTime = 0.2f;
    [SerializeField] bool destroyOnDeath = true;

    public int Current { get; private set; }
    public bool IsStunned { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    bool invulnerable, dead;
    Rigidbody2D rb;
    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        Current = maxHealth;
    }

    void Start() => OnHealthChanged?.Invoke(Current, maxHealth);

    public void TakeDamage(int amount, Vector2 source)
    {
        if (invulnerable || dead) return;

        Current = Mathf.Max(Current - amount, 0);
        OnHealthChanged?.Invoke(Current, maxHealth);

        if (Current == 0) { Die(); return; }
        StartCoroutine(HitRoutine(source));
    }

    IEnumerator HitRoutine(Vector2 source)
    {
        invulnerable = true;
        IsStunned = true;

        if (rb != null)
        {
            Vector2 dir = ((Vector2)transform.position - source).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce((dir + Vector2.up * 0.5f).normalized * knockbackForce, ForceMode2D.Impulse);
        }

        yield return new WaitForSeconds(stunTime);
        IsStunned = false;

        float t = stunTime;
        while (t < invulnerableTime)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            t += 0.1f;
        }
        if (sr != null) sr.enabled = true;
        invulnerable = false;
    }

    public void Heal(int amount)
    {
        Current = Mathf.Min(Current + amount, maxHealth);
        OnHealthChanged?.Invoke(Current, maxHealth);
    }

    public void ResetHealth()
    {
        StopAllCoroutines();
        dead = false;
        invulnerable = false;
        IsStunned = false;
        if (sr != null) sr.enabled = true;
        Current = maxHealth;
        OnHealthChanged?.Invoke(Current, maxHealth);
    }

    public void Kill()
    {
        if (dead) return;
        Current = 0;
        OnHealthChanged?.Invoke(Current, maxHealth);
        Die();
    }

    void Die()
    {
        dead = true;
        OnDeath?.Invoke();
        if (destroyOnDeath) Destroy(gameObject);
    }
}