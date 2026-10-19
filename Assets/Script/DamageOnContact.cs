using UnityEngine;

public class DamageOnContactEnemy : MonoBehaviour
{
    [SerializeField] int damage = 1;

    void OnCollisionStay2D(Collision2D col) => Hit(col.collider);
    void OnTriggerStay2D(Collider2D other)  => Hit(other);

    void Hit(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (other.TryGetComponent(out Health h))
            h.TakeDamage(damage, transform.position);
    }
}