using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float speed = 6f;

    [Header("Salto")]
    [SerializeField] float jumpForce = 12f;
    [SerializeField] float coyoteTime = 0.1f;
    [SerializeField] float jumpBuffer = 0.1f;
    [SerializeField] AudioClip jumpSound;

    [Header("Suelo")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float checkRadius = 0.2f;
    [SerializeField] LayerMask groundLayer;

    Rigidbody2D rb;
    Health health;
    Animator animator;

    float moveX;
    float coyoteCounter;
    float bufferCounter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        // Busca el Animator en el personaje o en sus hijos.
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Leer movimiento horizontal.
        moveX = Input.GetAxisRaw("Horizontal");

        // Girar hacia la dirección del movimiento.
        if (moveX != 0f)
        {
            transform.localScale = new Vector3(
                Mathf.Sign(moveX), 1f, 1f
            );
        }

        // Comprobar si el detector toca el suelo.
        bool grounded = Physics2D.OverlapCircle(
            groundCheck.position,
            checkRadius,
            groundLayer
        );

        // Margen para saltar después de abandonar una plataforma.
        coyoteCounter = grounded
            ? coyoteTime
            : coyoteCounter - Time.deltaTime;

        // Recordar brevemente la pulsación de salto.
        bufferCounter = Input.GetButtonDown("Jump")
            ? jumpBuffer
            : bufferCounter - Time.deltaTime;

        // Ejecutar el salto.
        if (!health.IsStunned &&
            bufferCounter > 0f &&
            coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            AudioManager.Play(jumpSound);

            bufferCounter = 0f;
            coyoteCounter = 0f;
        }

        // Reducir la altura al soltar el botón de salto.
        if (Input.GetButtonUp("Jump") &&
            rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * 0.5f
            );
        }

        // ANIMACIONES
        float velocidadY = rb.linearVelocity.y;

        // Al despegar, el detector puede seguir tocando el suelo.
        bool enSueloAnimacion = grounded && velocidadY <= 0.1f;

        bool caminando = Mathf.Abs(moveX) > 0.01f
                         && enSueloAnimacion
                         && !health.IsStunned;

        bool saltando = !enSueloAnimacion && velocidadY > 0.01f;
        bool cayendo = !enSueloAnimacion && velocidadY <= 0f;

        animator.SetBool("EnSuelo", enSueloAnimacion);
        animator.SetBool("Caminando", caminando);
        animator.SetBool("Saltando", saltando);
        animator.SetBool("Cayendo", cayendo);
    }

    void FixedUpdate()
    {
        if (health.IsStunned) return;

        rb.linearVelocity = new Vector2(
            moveX * speed,
            rb.linearVelocity.y
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            checkRadius
        );
    }
}