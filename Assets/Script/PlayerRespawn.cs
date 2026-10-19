using UnityEngine;

[RequireComponent(typeof(Health), typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    Health health;
    Rigidbody2D rb;

    void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start() => Checkpoint.lastPoint = transform.position;

    void OnEnable()  => health.OnDeath += Respawn;
    void OnDisable() => health.OnDeath -= Respawn;

    void Respawn()
    {
        GameManager.Instance.LoseLife();
        if (GameManager.Instance.Lives <= 0) return;

        rb.linearVelocity = Vector2.zero;
        transform.position = Checkpoint.lastPoint;
        health.ResetHealth();
    }
}