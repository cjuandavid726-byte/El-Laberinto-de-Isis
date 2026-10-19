using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int points = 10;
    [SerializeField] AudioClip sound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.AddScore(points);
        AudioManager.Play(sound);
        Destroy(gameObject);
    }
}