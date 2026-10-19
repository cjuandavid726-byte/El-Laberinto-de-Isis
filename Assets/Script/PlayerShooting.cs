using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 0.3f;
    [SerializeField] AudioClip shootSound;
    float nextFire;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetButton("Fire1") && Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;

            Projectile p = ProjectilePool.Instance.Get(firePoint.position, Quaternion.identity);
            p.Launch(new Vector2(Mathf.Sign(transform.localScale.x), 0f));
            AudioManager.Play(shootSound);
        }
    }
}