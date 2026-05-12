using UnityEngine;
using System.Collections;

public class DinosaurEnemy : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource PrimerAudio;
    public AudioSource SegundoAudio;
    public AudioSource TercerAudio;
    [Header("Referencias")]
    [SerializeField] private Transform player;

    [Header("Configuración")]
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float pushForce = 30f;

    [Header("Flash Reaction")]
    [SerializeField] private float frightenedDuration = 3f;
    [SerializeField] private float fleeSpeedMultiplier = 1.5f;

    [Header("Wander Settings")]
    [SerializeField] private float wanderRadius = 12f;
    [SerializeField] private float changeDirDistance = 2f;

    [Header("Anti-Atoramiento")]
    [SerializeField] private float obstacleCheckDistance = 2f;
    [SerializeField] private LayerMask obstacleMask;

    private Animator animator;
    private float lastAttackTime;
    private bool canAttack = true;

    private bool isFrightened = false;
    private Coroutine frightCoroutine;

    private Vector3 wanderTarget;

    private bool playerInChaseRange = false;
    private float originalChaseRange;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
            else
                Debug.LogError("No hay objeto con tag 'Player'");
        }

        // Guardamos el rango original
        originalChaseRange = chaseRange;

        SetupCollider();
        StartRunningAnimation();
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Perseguir jugador
        if (distanceToPlayer <= chaseRange)
        {
            if (!playerInChaseRange)
            {
                PrimerAudio.Play();
                playerInChaseRange = true;
            }

            ChasePlayer();

            if (!isFrightened)
                CheckAttack();

            return;
        }
        else
        {
            playerInChaseRange = false;
        }

        // Wander cuando no persigue
        if (!isFrightened)
            WanderMove();
    }

    // ==================== WANDER SIN PARARSE ====================

    void WanderMove()
    {
        // Revisar si un obstáculo está frente a él
        if (IsObstacleInFront())
        {
            wanderTarget = GetRandomWanderPoint(); // cambiar dirección
        }

        // Si no hay destino inicial, crearlo
        if (wanderTarget == Vector3.zero)
            wanderTarget = GetRandomWanderPoint();

        Vector3 direction = wanderTarget - transform.position;
        direction.y = 0f;

        // Si llegó cerca → generar otro destino
        if (direction.magnitude < changeDirDistance)
        {
            wanderTarget = GetRandomWanderPoint();
            direction = wanderTarget - transform.position;
            direction.y = 0f;
        }

        // Rotación suave
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);

        // Movimiento continuo
        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    bool IsObstacleInFront()
    {
        return Physics.Raycast(
            transform.position + Vector3.up * 1f,
            transform.forward,
            obstacleCheckDistance,
            obstacleMask
        );
    }

    Vector3 GetRandomWanderPoint()
    {
        Vector2 random = Random.insideUnitCircle * wanderRadius;

        return new Vector3(
            transform.position.x + random.x,
            transform.position.y,
            transform.position.z + random.y
        );
    }

    // ==================== PERSECUCIÓN ====================

    void ChasePlayer()
    {
        
        float distance = Vector3.Distance(transform.position, player.position);

        Vector3 direction = isFrightened ?
            transform.position - player.position :
            player.position - transform.position;

        direction.y = 0;

        // Rotación
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Movimiento
        if (isFrightened || (distance > attackRange && canAttack))
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    // ==================== ATAQUE ====================

    void CheckAttack()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange && Time.time - lastAttackTime >= attackCooldown)
        {
            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        lastAttackTime = Time.time;
        SegundoAudio.Play();
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            playerHealth.TakeDamage(1);

        ApplyPushToPlayer();
        StartCoroutine(AttackCooldown());
    }

    IEnumerator AttackCooldown()
    {
        
        canAttack = false;

        yield return new WaitForSeconds(1f);

        canAttack = true;
    }

    void ApplyPushToPlayer()
    {
        Vector3 pushDirection = (player.position - transform.position).normalized;
        pushDirection.y = 0f;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            controller.Move(pushDirection * pushForce * 0.1f);
    }

    // ==================== FLASH ====================

    public void Frighten()
    {
        TercerAudio.Play();
        if (isFrightened) return;

        wanderTarget = Vector3.zero;

        if (frightCoroutine != null)
            StopCoroutine(frightCoroutine);

        frightCoroutine = StartCoroutine(FrightenedState());
    }

    IEnumerator FrightenedState()
    {
        isFrightened = true;
        canAttack = false;

        float originalSpeed = moveSpeed;

       
        chaseRange = originalChaseRange * 3f;

        moveSpeed *= fleeSpeedMultiplier;

        yield return new WaitForSeconds(frightenedDuration);

      
        chaseRange = originalChaseRange;

        moveSpeed = originalSpeed;
        canAttack = true;
        isFrightened = false;

        // Al terminar, asignamos nuevo wander
        wanderTarget = GetRandomWanderPoint();
    }

    // ==================== ANTI-ATORAMIENTO POR CHOQUE ====================

    private void OnCollisionEnter(Collision collision)
    {
        wanderTarget = GetRandomWanderPoint(); // cambiar dirección al chocar
    }

    private void OnTriggerEnter(Collider other)
    {
        // Si choca con algo que NO sea el jugador
        if (!other.CompareTag("Player"))
        {
            wanderTarget = GetRandomWanderPoint();
        }
    }

    // ==================== COLLIDER ====================

    void SetupCollider()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            BoxCollider box = gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(1f, 2f, 1f);
            box.center = new Vector3(0, 1f, 0);
            col = box;
        }

        col.isTrigger = true;
    }

    // ==================== ANIMACIÓN ====================

    void StartRunningAnimation()
    {
        if (animator != null)
            animator.SetBool("IsRunning", true);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + Vector3.up + transform.forward * obstacleCheckDistance);
    }
}