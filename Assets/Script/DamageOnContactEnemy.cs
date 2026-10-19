using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    [SerializeField] int damage = 1;

    [Header("Animaciones")]
    [SerializeField] Animator animator;

    void OnCollisionStay2D(Collision2D col) => Hit(col.collider);
    void OnTriggerStay2D(Collider2D other)  => Hit(other);

  void Awake()
    {
            animator = GetComponentInChildren<Animator>();

    }
    void Hit(Collider2D other)
    {
         animator.SetBool("Atacando", true);
        if (!other.CompareTag("Player")) return;
        if (other.TryGetComponent(out Health h))
            h.TakeDamage(damage, transform.position);
           
    }
    
}