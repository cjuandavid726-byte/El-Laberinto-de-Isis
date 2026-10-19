using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyScore : MonoBehaviour
{
    [SerializeField] int points = 50;
    Health health;

    void Awake() => health = GetComponent<Health>();
    void OnEnable()  => health.OnDeath += Award;
    void OnDisable() => health.OnDeath -= Award;

    void Award()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(points);
    }
}