using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }

    [SerializeField] Projectile prefab;
    [SerializeField] int defaultCapacity = 20;
    [SerializeField] int maxSize = 100;

    ObjectPool<Projectile> pool;

    void Awake()
    {
        Instance = this;

        pool = new ObjectPool<Projectile>(
            createFunc:      CreateProjectile,
            actionOnGet:     p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => Destroy(p.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultCapacity,
            maxSize:         maxSize);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    Projectile CreateProjectile()
    {
        Projectile p = Instantiate(prefab);
        p.SetPool(pool);
        return p;
    }

    public Projectile Get(Vector2 position, Quaternion rotation)
    {
        Projectile p = pool.Get();
        p.transform.SetPositionAndRotation(position, rotation);
        return p;
    }
}