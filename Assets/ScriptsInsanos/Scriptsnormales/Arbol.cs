using UnityEngine;

public class Arbol : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 30f;          
    [SerializeField] private GameObject dropPrefab;       

    public void TakeDamage(float damage)
    {
        Debug.Log("Auch, le pegaste al arbol" + damage);

        // NUEVO: vida y drop
        health -= damage;
        if (health <= 0)
        {
            if (dropPrefab != null)
            {
                Instantiate(dropPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}