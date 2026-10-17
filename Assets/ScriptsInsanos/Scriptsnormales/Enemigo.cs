using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour, IDamageable
{
    [Header("Vida y recompensa")]
    [SerializeField] private float health = 100f;
    [SerializeField] private ItemSO reward;

    [Header("Detección y ataque")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float attackRadius = 2f;
    [SerializeField] private float attackDamage = 5f;
    [SerializeField] private float timeBetweenAttacks = 1f;
    [SerializeField] private LayerMask playerMask;

    private NavMeshAgent agent;    
    private Transform player;        
    private bool canAttack = true;   
    private bool chaseForever;       

    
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
    }

    
    public void SetChaseForever()
    {
        chaseForever = true;
    }

    private void Update()
    {
        if (player == null) { return; }

        // Detección del jugador
        if (chaseForever || Physics.CheckSphere(transform.position, detectionRadius, playerMask))
        {
            agent.SetDestination(player.position);
        }

        // Ataque al jugador
        if (canAttack && Physics.CheckSphere(transform.position, attackRadius, playerMask))
        {
            Vector3 direction = player.position - transform.position;
            Ray attackRay = new Ray(transform.position, direction);

            Debug.DrawRay(transform.position, direction.normalized * attackRadius, Color.red, 0.5f);

            if (Physics.Raycast(attackRay, out RaycastHit hit, attackRadius, playerMask))
            {
                if (hit.collider.TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    damageable.TakeDamage(attackDamage);
                }

                canAttack = false;
                StartCoroutine(ResetAttack());
            }
        }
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

    private void Die()
    {
        Debug.Log("Lo mataste:C");

        Inventory inventory = FindFirstObjectByType<Inventory>();
        if (inventory != null && reward != null)
        {
            inventory.AddItem(reward);
        }

        Died?.Invoke();   
        Destroy(gameObject);
    }

    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}