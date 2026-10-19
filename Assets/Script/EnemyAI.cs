using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    enum State { Patrol, Chase, Attack }

    [Header("Velocidad")]
    [SerializeField] float patrolSpeed = 2f;
    [SerializeField] float chaseSpeed = 3.5f;

    [Header("Rangos")]
    [SerializeField] float detectionRange = 6f;
    [SerializeField] float loseRange = 9f;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] float verticalTolerance = 1.5f;

    [Header("Sensores")]
    [SerializeField] Transform wallCheck;
    [SerializeField] Transform edgeCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float checkRadius = 0.15f;

    [Header("Ataque")]
    [SerializeField] int damage = 1;
    [SerializeField] float attackCooldown = 1f;

    [Header("Animaciones")]
    [SerializeField] Animator animator;

    Rigidbody2D rb;
    Health health;

    Transform player;
    Health playerHealth;

    State state = State.Patrol;

    int dir = 1;
    float nextAttack;
    float nextFlip;

    // Impide aplicar daño varias veces durante el mismo ataque.
    bool golpeAplicado;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        Face();
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");

        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f || animator == null) return;

        // Esperar a que termine completamente la animación.
        if (state == State.Attack)
        {
            AnimatorStateInfo animacion =
                animator.GetCurrentAnimatorStateInfo(0);

            if (animacion.IsName("Base Layer.Atacar") &&
                !animator.IsInTransition(0) &&
                animacion.normalizedTime >= 1f)
            {
                
                nextAttack = Time.time + attackCooldown;
                state = State.Chase;
            }
        }

        animator.SetBool("Patruyando", state == State.Patrol);
        animator.SetBool("Casando", state == State.Chase);
        animator.SetBool("Atacando", state == State.Attack);
    }

    void FixedUpdate()
    {
        if (health.IsStunned) return;

        float dx = 0f;
        float dist = float.MaxValue;
        bool reachable = false;

        if (player != null)
        {
            Vector2 diff = player.position - transform.position;

            dx = diff.x;
            dist = diff.magnitude;
            reachable = Mathf.Abs(diff.y) <= verticalTolerance;
        }

        switch (state)
        {
            case State.Patrol:
                Move(dir * patrolSpeed);

                if (BlockedAhead() && Time.time >= nextFlip)
                {
                    SetDirection(-dir);
                    nextFlip = Time.time + 0.5f;
                }

                if (reachable && dist < detectionRange)
                {
                    state = State.Chase;
                }
                break;

            case State.Chase:
                if (!reachable || dist > loseRange)
                {
                    state = State.Patrol;
                    break;
                }

                if (Mathf.Abs(dx) > 0.3f)
                {
                    SetDirection(dx > 0f ? 1 : -1);
                }

                if (dist < attackRange)
                {
                    Move(0f);

                    // Empezar otro ataque solamente si ya puede.
                    if (Time.time >= nextAttack)
                    {
                        golpeAplicado = false;
                        state = State.Attack;
                    }
                }
                else
                {
                    Move(BlockedAhead() ? 0f : dir * chaseSpeed);
                }
                break;

            case State.Attack:
                Move(0f);

                // Un solo golpe por reproducción de la animación.
                if (!golpeAplicado)
                {
                    golpeAplicado = true;

                    if (playerHealth != null &&
                        reachable &&
                        dist <= attackRange * 1.2f)
                    {
                        playerHealth.TakeDamage(
                            damage,
                            transform.position
                        );
                    }
                }

                // Permanece aquí hasta que Update detecte
                // que la animación terminó, aunque el jugador se aleje.
                break;
        }
    }

    void Move(float x)
    {
        rb.linearVelocity = new Vector2(
            x,
            rb.linearVelocity.y
        );
    }

    bool BlockedAhead()
    {
        bool wall = Physics2D.OverlapCircle(
            wallCheck.position,
            checkRadius,
            groundLayer
        );

        bool ground = Physics2D.OverlapCircle(
            edgeCheck.position,
            checkRadius,
            groundLayer
        );

        return wall || !ground;
    }

    void SetDirection(int d)
    {
        if (dir == d) return;

        dir = d;
        Face();
    }

    void Face()
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (wallCheck != null)
        {
            Gizmos.color = Physics2D.OverlapCircle(
                wallCheck.position, checkRadius, groundLayer
            ) ? Color.red : Color.cyan;

            Gizmos.DrawWireSphere(wallCheck.position, checkRadius);
        }

        if (edgeCheck != null)
        {
            Gizmos.color = Physics2D.OverlapCircle(
                edgeCheck.position, checkRadius, groundLayer
            ) ? Color.green : Color.red;

            Gizmos.DrawWireSphere(edgeCheck.position, checkRadius);
        }
    }
}