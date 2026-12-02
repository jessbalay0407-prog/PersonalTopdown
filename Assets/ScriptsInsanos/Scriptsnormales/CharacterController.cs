using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] CharacterController characterController;
    [SerializeField] private float speed;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackRange = 1.5f;

    [SerializeField] private float interactableRadius = 1.5f;
    [SerializeField] private LayerMask attackerLayer = 1 << 6;

    private Inventory inventory;   
    private float attackTimer;     

    private void Awake()           
    {
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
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
                    damageable.TryDamage(damage, attackerLayer);
                }
            }
        }

        Interaction();
    }

    private void Interaction()
    {
        IInteractable closestInteractable = null;
        List<Collider> interactableColliders = Physics.OverlapSphere(transform.position + transform.forward, interactableRadius).ToList();
        float closestDistance = 1000f;

        if (interactableColliders.Count > 0)
        {
            foreach (Collider collider in interactableColliders)
            {
                if (collider.transform.TryGetComponent<IInteractable>(out IInteractable interactable))
                {
                    if (Vector3.Distance(collider.transform.position, transform.position) < closestDistance)
                    {
                        closestInteractable = interactable;
                        closestDistance = Vector3.Distance(collider.transform.position, transform.position);
                    }
                }
            }
        }
        else
        {
            closestInteractable = null;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            closestInteractable?.Interact();
        }
    }
}
