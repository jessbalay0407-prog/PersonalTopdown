using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] CharacterController characterController;
    [SerializeField] private float speed;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackRange = 1.5f;

    private Inventory inventory;   
    private float attackTimer;     

    private void Awake()           
    {
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
        // Movimiento
        Vector3 movementVector = Vector3.zero;

        movementVector.x = Input.GetAxisRaw("Horizontal");
        movementVector.y = 0;
        movementVector.z = Input.GetAxisRaw("Vertical");

        characterController.Move(movementVector * Time.deltaTime * speed);

       
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, 100f))
        {
            Vector3 position = hitInfo.point;
            position.y = transform.position.y;

            transform.LookAt(position);
        }

        
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }

        // Ataque melee
        if (Input.GetMouseButtonDown(0) && attackTimer <= 0)   
        {
           
            float damage = 5f;
            float cooldown = 0.5f;

            if (inventory != null && inventory.CurrentWeapon != null)
            {
                damage = inventory.CurrentWeapon.damage;
                cooldown = inventory.CurrentWeapon.attackSpeed;
            }

            attackTimer = cooldown;

            Collider[] hitEnemies = Physics.OverlapSphere(
                transform.position,
                attackRange,
                enemyLayer
            );

            foreach (Collider enemy in hitEnemies)
            {
                if (enemy.TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    damageable.TakeDamage(damage);   
                }
            }
        }
    }
}