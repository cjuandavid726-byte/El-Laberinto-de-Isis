using UnityEngine;
using UnityEngine.Pool;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] int damage = 1;
    [SerializeField] float lifeTime = 2f;

    ObjectPool<Projectile> pool;
    Rigidbody2D rb;
    bool released;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    public void SetPool(ObjectPool<Projectile> p) => pool = p;

    public void Launch(Vector2 direction)
    {
        released = false;
        rb.linearVelocity = direction * speed;
        CancelInvoke();
        Invoke(nameof(Release), lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (released) return;

        if (other.TryGetComponent(out Health h))
            h.TakeDamage(damage, transform.position);

        Release();
    }

    void Release()
    {
        if (released) return;
        released = true;
        CancelInvoke();
        rb.linearVelocity = Vector2.zero;

        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}