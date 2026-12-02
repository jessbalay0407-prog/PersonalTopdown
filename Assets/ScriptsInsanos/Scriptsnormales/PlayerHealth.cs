using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 100f;
    [SerializeField] private LayerMask hitByMask = 1 << 3;
    [SerializeField] private float invulnerableTime = 1f;

    private float invulnerableTimer;
    private bool isDead;

    public float Health { get => health; set => health = value; }
    public LayerMask hitBy { get => hitByMask; set => hitByMask = value; }
    public bool IsDead => isDead;

    public event System.Action Died;

    private void Update()
    {
        if (invulnerableTimer > 0)
        {
            invulnerableTimer -= Time.deltaTime;
        }
    }

    public void TryDamage(float newDamage, LayerMask attacker)
    {
        if ((hitBy.value & attacker.value) == 0) { return; }
        if (isDead || invulnerableTimer > 0) { return; }

        TakeDamage(newDamage);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) { return; }

        health -= damage;
        invulnerableTimer = invulnerableTime;
        Debug.Log("Te quitaron " + damage + " auch, te queda: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead) { return; }

        isDead = true;
        Debug.Log("Moriste");
        Died?.Invoke();
    }
}
