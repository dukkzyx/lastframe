using UnityEngine;
using System.Collections;

public class PteroEnemy : MonoBehaviour
{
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

    // 🔵 NUEVO: descenso cada 10s
    [Header("Descenso Volador")]
    [SerializeField] private float descendInterval = 10f;
    [SerializeField] private float descendDuration = 5f;
    [SerializeField] private float descendSpeed = 3f;

    private Animator animator;
    private float lastAttackTime;
    private bool canAttack = true;

    private bool isFrightened = false;
    private Coroutine frightCoroutine;

    private Vector3 wanderTarget;

    // 🔥 NUEVO: Guardar rango original
    private float originalChaseRange;

    // 🔵 NUEVO
    private bool isDescending = false;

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

        originalChaseRange = chaseRange;

        SetupCollider();
        StartRunningAnimation();

        StartCoroutine(DescendRoutine());
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            ChasePlayer();

            if (!isFrightened)
                CheckAttack();

            return;
        }

        if (!isFrightened && !isDescending)
            WanderMove();
    }

    // ==================== WANDER ====================

    void WanderMove()
    {
        if (IsObstacleInFront())
        {
            wanderTarget = GetRandomWanderPoint();
        }

        if (wanderTarget == Vector3.zero)
            wanderTarget = GetRandomWanderPoint();

        Vector3 direction = wanderTarget - transform.position;

        if (direction.magnitude < changeDirDistance)
        {
            wanderTarget = GetRandomWanderPoint();
            direction = wanderTarget - transform.position;
        }

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);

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
        Vector3 random = Random.insideUnitSphere * wanderRadius;
        return transform.position + random;
    }

    // ==================== PERSECUCIÓN ====================

    void ChasePlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        Vector3 direction = isFrightened ?
            transform.position - player.position :
            player.position - transform.position;

        if (isFrightened)
            direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                rotationSpeed * Time.deltaTime
            );
        }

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

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            playerHealth.TakeDamage(1);

        ApplyPushToPlayer();
        StartCoroutine(AttackCooldown());
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;

        yield return new WaitForSeconds(0.5f);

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

        wanderTarget = GetRandomWanderPoint();
    }

    // ==================== DESCENSO CADA 10s ====================

    IEnumerator DescendRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(descendInterval);

            isDescending = true;
            float endTime = Time.time + descendDuration;

            while (Time.time < endTime)
            {
                transform.position += Vector3.down * descendSpeed * Time.deltaTime;
                yield return null;
            }

            isDescending = false;
        }
    }

    // ==================== ANTI-ATORAMIENTO Y REBOTE EN EL PISO ====================

    private void OnCollisionEnter(Collision collision)
    {
        // Mantengo tu lógica original
        wanderTarget = GetRandomWanderPoint();

        // Si toca el PISO
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Dino tocó el piso → sube");

            // Empuje hacia arriba (fuerte para que no atraviese)
            transform.position += Vector3.up * 2f;

            // Nueva dirección aleatoria hacia arriba
            wanderTarget = transform.position + new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(4f, 8f),  // impulso hacia arriba
                Random.Range(-5f, 5f)
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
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