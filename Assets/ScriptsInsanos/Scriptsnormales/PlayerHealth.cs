using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 100f;

    public void TakeDamage(float damage)
    {
        health -= damage;
        Debug.Log("Te quitaron " + damage + " auch, te queda: " + health);

        if (health <= 0)
        {
            Debug.Log("Moriste");
        }
    }
}