using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    enum State { Patrol, Chase, Attack }

    [Header("Velocidad")]
    [SerializeField] float patrolSpeed = 2f;
    [SerializeField] float chaseSpeed = 3.5f;

    [Header("Rangos de detección")]
    [SerializeField] float detectionRange = 6f;
    [SerializeField] float loseRange = 9f;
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

    // Ruta del ESTADO dentro del Animator.
    [SerializeField] string attackAnimation = "Base Layer.Atacar";

    Rigidbody2D rb;
    Health health;

    Transform player;
    Health playerHealth;

    State state = State.Patrol;

    int dir = 1;
    int attackAnimationHash;
    int attackStartFrame;

    float nextAttack;
    float nextFlip;

    // Permite detectar correctamente varios colliders del jugador.
    readonly HashSet<Collider2D> playerContacts =
        new HashSet<Collider2D>();

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null ||
            animator.runtimeAnimatorController == null)
        {
            Debug.LogError(
                "EnemyAI: falta asignar un Animator con Controller.",
                this
            );

            enabled = false;
            return;
        }

        attackAnimationHash = Animator.StringToHash(
            attackAnimation
        );

        if (!animator.HasState(0, attackAnimationHash))
        {
            Debug.LogError(
                "EnemyAI: no existe el estado " +
                attackAnimation +
                ". Revisa su nombre en el Animator.",
                this
            );

            enabled = false;
            return;
        }

        Face();
        UpdateAnimations();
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
        if (Time.timeScale == 0f) return;

        // No comprobar el final en el mismo frame
        // en el que se acaba de iniciar el ataque.
        if (state == State.Attack &&
            Time.frameCount > attackStartFrame)
        {
            AnimatorStateInfo animation =
                animator.GetCurrentAnimatorStateInfo(0);

            bool isAttackAnimation =
                animation.fullPathHash == attackAnimationHash;

            if (isAttackAnimation &&
                !animator.IsInTransition(0) &&
                animation.normalizedTime >= 1f)
            {
                FinishAttack();
            }
        }

        UpdateAnimations();
    }

    void FixedUpdate()
    {
        // Eliminar contactos de objetos destruidos o desactivados.
        playerContacts.RemoveWhere(
            c => c == null ||
                 !c.enabled ||
                 !c.gameObject.activeInHierarchy
        );

        if (health.IsStunned) return;

        // Bloquear la persecución mientras termina el ataque.
        if (state == State.Attack)
        {
            Move(0f);
            return;
        }

        // Si sigue tocando al jugador, esperar o atacar.
        if (playerContacts.Count > 0)
        {
            Move(0f);
            TryStartAttack();
            return;
        }

        float dx = 0f;
        float distance = float.MaxValue;
        bool reachable = false;

        if (player != null)
        {
            Vector2 difference =
                player.position - transform.position;

            dx = difference.x;
            distance = difference.magnitude;

            reachable =
                Mathf.Abs(difference.y) <= verticalTolerance;
        }

        switch (state)
        {
            case State.Patrol:
                if (BlockedAhead() && Time.time >= nextFlip)
                {
                    SetDirection(-dir);
                    nextFlip = Time.time + 0.5f;
                }

                Move(dir * patrolSpeed);

                if (reachable && distance < detectionRange)
                {
                    state = State.Chase;
                }
                break;

            case State.Chase:
                if (!reachable || distance > loseRange)
                {
                    state = State.Patrol;
                    Move(0f);
                    break;
                }

                if (Mathf.Abs(dx) > 0.05f)
                {
                    SetDirection(dx > 0f ? 1 : -1);
                }

                // Se acerca hasta tocar al jugador.
                Move(BlockedAhead() ? 0f : dir * chaseSpeed);
                break;
        }
    }

    void TryStartAttack()
    {
        if (!isActiveAndEnabled ||
            Time.timeScale == 0f ||
            health.IsStunned ||
            state == State.Attack ||
            Time.time < nextAttack ||
            player == null ||
            playerContacts.Count == 0)
        {
            return;
        }

        float dx = player.position.x - transform.position.x;

        if (Mathf.Abs(dx) > 0.05f)
        {
            SetDirection(dx > 0f ? 1 : -1);
        }

        state = State.Attack;
        attackStartFrame = Time.frameCount;

        Move(0f);

        // Activa Atacando y desactiva los otros parámetros.
        UpdateAnimations();

        // Inicia el ataque desde el primer frame.
        // Se llama una sola vez por ataque.
        animator.Play(attackAnimationHash, 0, 0f);

        // Un solo daño al comenzar cada ataque.
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(
                damage,
                transform.position
            );
        }
    }

    void FinishAttack()
    {
        nextAttack = Time.time + attackCooldown;

        state = player != null
            ? State.Chase
            : State.Patrol;

        UpdateAnimations();
    }

    void UpdateAnimations()
    {
        // Se conservan los nombres de tus parámetros.
        animator.SetBool(
            "Patruyando",
            state == State.Patrol
        );

        animator.SetBool(
            "Casando",
            state == State.Chase
        );

        animator.SetBool(
            "Atacando",
            state == State.Attack
        );
    }

    void RegisterContact(Collider2D other)
    {
        if (!isActiveAndEnabled || player == null) return;

        // También reconoce colliders en hijos del jugador.
        bool belongsToPlayer =
            other.transform == player ||
            other.transform.IsChildOf(player);

        if (!belongsToPlayer) return;

        playerContacts.Add(other);
        TryStartAttack();
    }

    // Contacto con colliders normales.
    void OnCollisionEnter2D(Collision2D collision)
    {
        RegisterContact(collision.collider);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        RegisterContact(collision.collider);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        playerContacts.Remove(collision.collider);
    }

    // Contacto con colliders que tienen Is Trigger activado.
    void OnTriggerEnter2D(Collider2D other)
    {
        RegisterContact(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        RegisterContact(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Salir del contacto no cancela el ataque actual.
        playerContacts.Remove(other);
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
        bool wall = wallCheck != null &&
            Physics2D.OverlapCircle(
                wallCheck.position,
                checkRadius,
                groundLayer
            ) != null;

        bool edge = edgeCheck != null &&
            Physics2D.OverlapCircle(
                edgeCheck.position,
                checkRadius,
                groundLayer
            ) == null;

        return wall || edge;
    }

    void SetDirection(int direction)
    {
        if (dir == direction) return;

        dir = direction;
        Face();
    }

    void Face()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * dir;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        if (wallCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(
                wallCheck.position,
                checkRadius
            );
        }

        if (edgeCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                edgeCheck.position,
                checkRadius
            );
        }
    }
}