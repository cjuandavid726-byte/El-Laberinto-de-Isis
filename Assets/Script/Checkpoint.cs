using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public static Vector3 lastPoint;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            lastPoint = transform.position;
    }
}