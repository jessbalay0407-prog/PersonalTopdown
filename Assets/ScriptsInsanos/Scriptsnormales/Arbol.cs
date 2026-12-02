using UnityEngine;

public class Arbol : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 30f;          
    [SerializeField] private GameObject dropPrefab;       

    [SerializeField] private LayerMask hitByMask = 1 << 6;

    public float Health { get => health; set => health = value; }
    public LayerMask hitBy { get => hitByMask; set => hitByMask = value; }

    public void TakeDamage(float damage)
    {
        Debug.Log("Auch, le pegaste al arbol" + damage);

        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (dropPrefab != null)
        {
            Instantiate(dropPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
