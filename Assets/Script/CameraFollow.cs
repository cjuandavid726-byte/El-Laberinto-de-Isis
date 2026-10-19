using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] float smoothTime = 0.2f;

    [Header("Límites del nivel")]
    [SerializeField] Vector2 minBounds = new Vector2(-10f, -5f);
    [SerializeField] Vector2 maxBounds = new Vector2(60f, 15f);

    Camera cam;
    Vector3 velocity;

    void Awake() => cam = GetComponent<Camera>();

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(target.position.x + offset.x,
                                      target.position.y + offset.y, -10f);
        Vector3 pos = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        pos.x = Mathf.Clamp(pos.x, minBounds.x + halfW, maxBounds.x - halfW);
        pos.y = Mathf.Clamp(pos.y, minBounds.y + halfH, maxBounds.y - halfH);

        transform.position = pos;
    }
}