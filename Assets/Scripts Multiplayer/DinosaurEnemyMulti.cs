using System.Collections;
using Photon.Pun;
using UnityEngine;

public class DinosaurEnemyMulti : MonoBehaviourPun
{
    [Header("Audio")]
    public AudioSource PrimerAudio;
    public AudioSource SegundoAudio;
    public AudioSource TercerAudio;

    [Header("Configuracion")]
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float pushForce = 30f;
    [SerializeField] private float attackOverlapRadius = 2f;
    [SerializeField] private bool debugAttackLogs = false;
    [SerializeField] private float targetRefreshInterval = 0.35f;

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
    private bool isFrightened;
    private bool playerInChaseRange;
    private float originalChaseRange;
    private Coroutine frightCoroutine;
    private Vector3 wanderTarget;
    private Transform targetPlayer;
    private Collider ownCollider;
    private float nextTargetRefreshTime;

    private static GameObject[] cachedTaggedPlayers = new GameObject[0];
    private static float nextGlobalPlayerRefreshTime;

    private bool HasNetworkAuthority => !PhotonNetwork.InRoom || PhotonNetwork.IsMasterClient;

    private void Start()
    {
        animator = GetComponent<Animator>();
        originalChaseRange = chaseRange;

        ownCollider = SetupCollider();
        StartRunningAnimation();
    }

    private void Update()
    {
        if (Time.time >= nextTargetRefreshTime || targetPlayer == null)
        {
            nextTargetRefreshTime = Time.time + targetRefreshInterval;
            targetPlayer = FindClosestTaggedPlayer(chaseRange);
        }

        if (targetPlayer != null)
        {
            if (GetDistanceToTransform(targetPlayer) > chaseRange)
                targetPlayer = null;

            if (targetPlayer == null)
            {
                playerInChaseRange = false;

                if (!isFrightened)
                    WanderMove();

                return;
            }

            if (!playerInChaseRange)
            {
                PlayAudio(0);
                playerInChaseRange = true;
            }

            ChasePlayer(targetPlayer);

            if (!isFrightened)
                CheckAttack(targetPlayer);

            return;
        }

        playerInChaseRange = false;

        if (!isFrightened)
            WanderMove();
    }

    private Transform FindClosestTaggedPlayer(float range)
    {
        if (Time.time >= nextGlobalPlayerRefreshTime)
        {
            nextGlobalPlayerRefreshTime = Time.time + targetRefreshInterval;
            cachedTaggedPlayers = GameObject.FindGameObjectsWithTag("Player");
        }

        Transform closest = null;
        float closestDistance = range;

        foreach (GameObject player in cachedTaggedPlayers)
        {
            if (player == null)
                continue;

            float distance = GetDistanceToTransform(player.transform);

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closest = player.transform;
            }
        }

        return closest;
    }

    private void WanderMove()
    {
        if (IsObstacleInFront())
            wanderTarget = GetRandomWanderPoint();

        if (wanderTarget == Vector3.zero)
            wanderTarget = GetRandomWanderPoint();

        Vector3 direction = wanderTarget - transform.position;
        direction.y = 0f;

        if (direction.magnitude < changeDirDistance)
        {
            wanderTarget = GetRandomWanderPoint();
            direction = wanderTarget - transform.position;
            direction.y = 0f;
        }

        if (direction == Vector3.zero)
            return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    private bool IsObstacleInFront()
    {
        return Physics.Raycast(
            transform.position + Vector3.up,
            transform.forward,
            obstacleCheckDistance,
            obstacleMask
        );
    }

    private Vector3 GetRandomWanderPoint()
    {
        Vector2 random = Random.insideUnitCircle * wanderRadius;

        return new Vector3(
            transform.position.x + random.x,
            transform.position.y,
            transform.position.z + random.y
        );
    }

    private void ChasePlayer(Transform player)
    {
        float distance = GetDistanceToTransform(player);

        Vector3 direction = isFrightened
            ? transform.position - player.position
            : player.position - transform.position;

        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }

        if (isFrightened || (distance > attackRange && canAttack))
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
    }

    private void CheckAttack(Transform player)
    {
        float distance = GetDistanceToTransform(player);
        bool cooldownReady = Time.time - lastAttackTime >= attackCooldown;

        if (debugAttackLogs && Time.frameCount % 30 == 0)
        {
            Debug.Log($"Dino attack check tag -> target={player.name}, distance={distance:F2}, cooldownReady={cooldownReady}");
        }

        if (distance <= attackRange && cooldownReady)
        {
            AttackPlayer(player);
        }
    }

    private void AttackPlayer(Transform player)
    {
        lastAttackTime = Time.time;
        Debug.Log($"Dino atacando por tag a {player.name}");
        PlayAudio(1);
        ApplyPushToPlayer(player);

        PlayerHealthMulti playerHealth = FindPlayerHealth(player);

        if (playerHealth != null)
        {
            playerHealth.ForceDamageFromDinosaur(1);
        }
        else
        {
            PlayerHealth legacyHealth = FindLegacyPlayerHealth(player);

            if (legacyHealth != null)
            {
                legacyHealth.TakeDamage(1);
            }
            else
            {
                Debug.LogWarning($"No encontre PlayerHealthMulti ni PlayerHealth para el objeto con tag Player ({player.name}).");
            }
        }

        StartCoroutine(AttackCooldown());
    }

    private IEnumerator AttackCooldown()
    {
        canAttack = false;

        yield return new WaitForSeconds(1f);

        canAttack = true;
    }

    private void ApplyPushToPlayer(Transform player)
    {
        Vector3 pushDirection = (player.position - transform.position).normalized;
        pushDirection.y = 0f;

        CharacterController controller = player.GetComponent<CharacterController>();

        if (controller == null)
            controller = player.GetComponentInParent<CharacterController>();

        if (controller == null)
            controller = player.GetComponentInChildren<CharacterController>();

        if (controller != null)
            controller.Move(pushDirection * pushForce * 0.1f);
    }

    private PlayerHealthMulti FindPlayerHealth(Transform player)
    {
        PlayerHealthMulti playerHealth = GetFirstEnabledHealth(player.GetComponents<PlayerHealthMulti>());

        if (playerHealth == null)
            playerHealth = GetFirstEnabledHealth(player.GetComponentsInParent<PlayerHealthMulti>(true));

        if (playerHealth == null)
            playerHealth = GetFirstEnabledHealth(player.GetComponentsInChildren<PlayerHealthMulti>(true));

        if (playerHealth == null)
            playerHealth = FindClosestPlayerHealthInScene(player.position);

        return playerHealth;
    }

    private PlayerHealthMulti GetFirstEnabledHealth(PlayerHealthMulti[] healthComponents)
    {
        foreach (PlayerHealthMulti health in healthComponents)
        {
            if (health != null && health.enabled && health.gameObject.activeInHierarchy)
                return health;
        }

        return null;
    }

    private PlayerHealthMulti FindClosestPlayerHealthInScene(Vector3 position)
    {
        PlayerHealthMulti[] allHealth = FindObjectsOfType<PlayerHealthMulti>(true);
        PlayerHealthMulti closest = null;
        float closestDistance = float.MaxValue;

        foreach (PlayerHealthMulti health in allHealth)
        {
            if (health == null || !health.enabled || !health.gameObject.activeInHierarchy || !health.gameObject.scene.IsValid() || !health.gameObject.scene.isLoaded)
                continue;

            float distance = Vector3.Distance(position, health.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = health;
            }
        }

        if (closest != null && debugAttackLogs)
            Debug.Log($"Dino uso PlayerHealthMulti mas cercano: {closest.name}, distancia={closestDistance:F2}");

        return closest;
    }

    private PlayerHealth FindLegacyPlayerHealth(Transform player)
    {
        PlayerHealth legacyHealth = player.GetComponent<PlayerHealth>();

        if (legacyHealth == null)
        {
            PlayerHealth[] parentHealth = player.GetComponentsInParent<PlayerHealth>(true);
            if (parentHealth.Length > 0)
                legacyHealth = parentHealth[0];
        }

        if (legacyHealth == null)
        {
            PlayerHealth[] childHealth = player.GetComponentsInChildren<PlayerHealth>(true);
            if (childHealth.Length > 0)
                legacyHealth = childHealth[0];
        }

        return legacyHealth;
    }

    private float GetDistanceToPlayer(PlayerHealthMulti playerHealth)
    {
        if (playerHealth == null)
            return float.MaxValue;

        CharacterController controller = playerHealth.GetComponent<CharacterController>();

        if (controller == null)
            controller = playerHealth.GetComponentInParent<CharacterController>();

        if (controller == null)
            controller = playerHealth.GetComponentInChildren<CharacterController>();

        if (controller != null)
            return GetHorizontalDistanceToBounds(controller.bounds);

        Collider playerCollider = playerHealth.GetComponent<Collider>();

        if (playerCollider == null)
            playerCollider = playerHealth.GetComponentInParent<Collider>();

        if (playerCollider == null)
            playerCollider = playerHealth.GetComponentInChildren<Collider>();

        if (playerCollider != null)
            return GetHorizontalDistanceToBounds(playerCollider.bounds);

        return GetDistanceToTransform(playerHealth.transform);
    }

    private bool IsTouchingPlayer(PlayerHealthMulti playerHealth)
    {
        CharacterController controller = playerHealth.GetComponent<CharacterController>();

        if (controller == null)
            controller = playerHealth.GetComponentInParent<CharacterController>();

        if (controller == null)
            controller = playerHealth.GetComponentInChildren<CharacterController>();

        if (controller != null)
            return GetHorizontalDistanceToBounds(controller.bounds) <= attackOverlapRadius;

        Collider playerCollider = playerHealth.GetComponent<Collider>();

        if (playerCollider == null)
            playerCollider = playerHealth.GetComponentInParent<Collider>();

        if (playerCollider == null)
            playerCollider = playerHealth.GetComponentInChildren<Collider>();

        if (playerCollider != null)
            return GetHorizontalDistanceToBounds(playerCollider.bounds) <= attackOverlapRadius;

        return GetDistanceToTransform(playerHealth.transform) <= attackRange;
    }

    private float GetDistanceToTransform(Transform target)
    {
        Vector3 from = transform.position;
        Vector3 to = target.position;
        from.y = 0f;
        to.y = 0f;
        return Vector3.Distance(from, to);
    }

    private float GetHorizontalDistanceToBounds(Bounds targetBounds)
    {
        Vector3 from = ownCollider != null ? ownCollider.bounds.center : transform.position;
        Vector3 to = targetBounds.ClosestPoint(from);

        from.y = 0f;
        to.y = 0f;

        return Vector3.Distance(from, to);
    }

    public void Frighten()
    {
        if (PhotonNetwork.InRoom && photonView != null)
        {
            photonView.RPC(nameof(FrightenRpc), RpcTarget.Others);
        }

        StartFrightenedState();
    }

    [PunRPC]
    private void FrightenRpc()
    {
        StartFrightenedState();
    }

    private void StartFrightenedState()
    {
        PlayAudio(2);

        if (isFrightened)
            return;

        wanderTarget = Vector3.zero;

        if (frightCoroutine != null)
            StopCoroutine(frightCoroutine);

        frightCoroutine = StartCoroutine(FrightenedState());
    }

    private IEnumerator FrightenedState()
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

    private void PlayAudio(int audioIndex)
    {
        PlayAudioLocal(audioIndex);
    }

    [PunRPC]
    private void PlayAudioRpc(int audioIndex)
    {
        PlayAudioLocal(audioIndex);
    }

    private void PlayAudioLocal(int audioIndex)
    {
        AudioSource source = null;

        switch (audioIndex)
        {
            case 0:
                source = PrimerAudio;
                break;
            case 1:
                source = SegundoAudio;
                break;
            case 2:
                source = TercerAudio;
                break;
        }

        if (source != null)
            source.Play();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (HasNetworkAuthority)
            wanderTarget = GetRandomWanderPoint();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!HasNetworkAuthority)
            return;

        if (other.GetComponentInParent<PlayerHealthMulti>() == null)
            wanderTarget = GetRandomWanderPoint();
    }

    private Collider SetupCollider()
    {
        Collider col = GetComponent<Collider>();

        if (col == null)
        {
            BoxCollider box = gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(1f, 2f, 1f);
            box.center = new Vector3(0f, 1f, 0f);
            col = box;
        }

        col.isTrigger = true;
        return col;
    }

    private void StartRunningAnimation()
    {
        if (animator != null)
            animator.SetBool("IsRunning", true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.magenta;
        Vector3 overlapCenter = Application.isPlaying && ownCollider != null ? ownCollider.bounds.center : transform.position;
        Gizmos.DrawWireSphere(overlapCenter, attackOverlapRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position + Vector3.up, transform.position + Vector3.up + transform.forward * obstacleCheckDistance);
    }
}