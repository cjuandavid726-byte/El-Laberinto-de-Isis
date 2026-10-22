using UnityEngine;

[DisallowMultipleComponent]
public class MariposaSeguidora : MonoBehaviour
{
    [SerializeField] Transform jugador;
    [SerializeField] Vector2 separacion = new Vector2(-1.5f, 1.5f);

    [Min(0.01f)]
    [SerializeField] float suavidad = 0.35f;

    [Min(0f)]
    [SerializeField] float amplitudFlotacion = 0.15f;

    [Min(0f)]
    [SerializeField] float velocidadFlotacion = 3f;

    Vector3 velocidad;
    SpriteRenderer sprite;

    void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (jugador == null || Time.deltaTime <= 0f) return;

        // Tu PlayerController gira al gato cambiando el signo de su escala X.
        float direccion = jugador.localScale.x < 0f ? -1f : 1f;

        Vector3 destino = jugador.position;
        destino.x += separacion.x * direccion;
        destino.y += separacion.y +
            Mathf.Sin(Time.time * velocidadFlotacion) * amplitudFlotacion;

        // Conserva su profundidad dentro de la escena 2D.
        destino.z = transform.position.z;

        float posicionAnteriorX = transform.position.x;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            destino,
            ref velocidad,
            Mathf.Max(0.01f, suavidad)
        );

        // Los sprites de la mariposa miran originalmente a la derecha.
        float movimientoX = transform.position.x - posicionAnteriorX;

        if (sprite != null && Mathf.Abs(movimientoX) > 0.001f)
            sprite.flipX = movimientoX < 0f;
    }
}