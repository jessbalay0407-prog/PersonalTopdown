using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrullaje,
    Persecucion,
    Confusion,
    Ataque
}

public class Enemigo : MonoBehaviour, IDamageable
{
    [Header("Vida y recompensa")]
    [SerializeField] private float health = 100f;
    [SerializeField] private ItemSO reward;
    [SerializeField] private GameObject dropPrefab;
    [Range(0f, 1f)] [SerializeField] private float dropChance = 1f;

    [SerializeField] private LayerMask hitByMask = 1 << 6;

    public float Health { get => health; set => health = value; }
    public LayerMask hitBy { get => hitByMask; set => hitByMask = value; }

    [Header("Detección y ataque")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float attackRadius = 2f;
    [SerializeField] private float attackDamage = 5f;
    [SerializeField] private float timeBetweenAttacks = 1f;
    [SerializeField] private LayerMask playerMask;

    [Header("Estado actual (solo para ver en el Inspector)")]
    [SerializeField] private EnemyState currentState = EnemyState.Patrullaje;

    [Header("1) Patrullaje")]
    [SerializeField] private float patrolRadius = 4f;
    [SerializeField] private float timeBetweenPatrolPoints = 3f;
    [SerializeField] private float patrolSpeed = 2f;

    [Header("2) Persecución")]
    [SerializeField] private float chaseSpeed = 3.5f;

    [Header("3) Confusión")]
    [SerializeField] private float confusionTime = 3f;
    [SerializeField] private float lookAroundSpeed = 120f;

    [Header("4) Ataque (avalanzarse)")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDistance = 4f;
    [SerializeField] private float dashHitRadius = 0.9f;
    [SerializeField] private LayerMask attackerLayer = 1 << 3;

    private NavMeshAgent agent;    
    private Transform player;        
    private bool canAttack = true;   
    private bool chaseForever;       

    private Vector3 patrolCenter;
    private Vector3 lastKnownPosition;
    private float stateTimer;
    private Vector3 dashDirection;
    private float dashTraveled;
    private bool dashHit;

    public event System.Action Died;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            player = playerController.transform;
        }

        patrolCenter = transform.position;
        ChangeState(EnemyState.Patrullaje);
    }

    public void SetChaseForever()
    {
        chaseForever = true;
    }

    private void Update()
    {
        if (player == null) { return; }

        if (chaseForever && currentState == EnemyState.Patrullaje)
        {
            ChangeState(EnemyState.Persecucion);
        }

        switch (currentState)
        {
            case EnemyState.Patrullaje:  PatrolState();  break;
            case EnemyState.Persecucion: ChaseState();   break;
            case EnemyState.Confusion:   ConfusionState(); break;
            case EnemyState.Ataque:      AttackState();  break;
        }
    }

    private void ChangeState(EnemyState newState)
    {
        currentState = newState;
        stateTimer = 0f;
        Debug.Log(name + " cambió a: " + newState);

        switch (newState)
        {
            case EnemyState.Patrullaje:
                agent.isStopped = false;
                agent.speed = patrolSpeed;
                stateTimer = timeBetweenPatrolPoints;
                break;

            case EnemyState.Persecucion:
                agent.isStopped = false;
                agent.speed = chaseSpeed;
                break;

            case EnemyState.Confusion:
                agent.isStopped = true;
                agent.ResetPath();
                break;

            case EnemyState.Ataque:
                agent.isStopped = true;
                agent.ResetPath();
                dashDirection = player.position - transform.position;
                dashDirection.y = 0f;
                dashDirection.Normalize();
                dashTraveled = 0f;
                dashHit = false;
                canAttack = false;
                break;
        }
    }

    private void PatrolState()
    {
        if (CanSeePlayer())
        {
            ChangeState(EnemyState.Persecucion);
            return;
        }

        stateTimer += Time.deltaTime;
        if (stateTimer >= timeBetweenPatrolPoints)
        {
            stateTimer = 0f;

            Vector3 randomPoint = patrolCenter + Random.insideUnitSphere * patrolRadius;
            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    private void ChaseState()
    {
        if (chaseForever || CanSeePlayer())
        {
            lastKnownPosition = player.position;
        }

        agent.SetDestination(lastKnownPosition);

        if (canAttack && Physics.CheckSphere(transform.position, attackRadius, playerMask))
        {
            ChangeState(EnemyState.Ataque);
            return;
        }

        if (!chaseForever && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f && !CanSeePlayer())
        {
            ChangeState(EnemyState.Confusion);
        }
    }

    private void ConfusionState()
    {
        transform.Rotate(0f, lookAroundSpeed * Time.deltaTime, 0f);

        if (CanSeePlayer())
        {
            ChangeState(EnemyState.Persecucion);
            return;
        }

        stateTimer += Time.deltaTime;
        if (stateTimer >= confusionTime)
        {
            Debug.Log(name + ": no lo encontré, voy a patrullar esta zona");
            patrolCenter = transform.position;
            ChangeState(EnemyState.Patrullaje);
        }
    }

    private void AttackState()
    {
        float step = dashSpeed * Time.deltaTime;
        agent.Move(dashDirection * step);
        dashTraveled += step;

        if (!dashHit)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, dashHitRadius, playerMask);
            foreach (Collider hit in hits)
            {
                IDamageable damageable = hit.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TryDamage(attackDamage, attackerLayer);
                    Debug.Log(name + " te golpeó al avalanzarse");
                    dashHit = true;
                    dashTraveled = dashDistance;
                    break;
                }
            }
        }

        if (dashTraveled >= dashDistance)
        {
            StartCoroutine(ResetAttack());
            lastKnownPosition = player.position;
            ChangeState(EnemyState.Persecucion);
        }
    }

    private bool CanSeePlayer()
    {
        if (!Physics.CheckSphere(transform.position, detectionRadius, playerMask)) { return false; }

        Vector3 eye = transform.position + Vector3.up * 0.5f;
        Vector3 toPlayer = (player.position + Vector3.up * 0.5f) - eye;

        if (Physics.Raycast(eye, toPlayer.normalized, out RaycastHit hit, detectionRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider.GetComponentInParent<PlayerController>() != null;
        }
        return false;
    }

    private IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(timeBetweenAttacks);
        canAttack = true;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Hiciste " + damage + " de daño al enemigo, le queda: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Debug.Log("Lo mataste:C");

        DropReward();

        Died?.Invoke();   
        Destroy(gameObject);
    }

    private void DropReward()
    {
        if (reward == null || Random.value > dropChance) { return; }

        if (dropPrefab != null)
        {
            Vector3 dropPosition = transform.position;
            dropPosition.y = 0.5f;
            GameObject drop = Instantiate(dropPrefab, dropPosition, Quaternion.identity);
            if (drop.TryGetComponent<ItemPickup>(out ItemPickup pickup))
            {
                pickup.SetItem(reward);
            }
            Debug.Log("El enemigo soltó: " + reward.itemName);
            return;
        }

        Inventory inventory = FindFirstObjectByType<Inventory>();
        if (inventory != null)
        {
            inventory.AddItem(reward);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);

        Gizmos.color = Color.cyan;
        Vector3 center = Application.isPlaying ? patrolCenter : transform.position;
        Gizmos.DrawWireSphere(center, patrolRadius);
    }
}
