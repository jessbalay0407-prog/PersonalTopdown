using UnityEngine;

public interface IDamageable
{
    float Health { get; set; }
    LayerMask hitBy { get; set; }

    void TakeDamage(float damage);

    void Die();

    public virtual void TryDamage(float newDamage, LayerMask attacker)
    {
        if ((hitBy.value & attacker.value) == 0) { return; }
        if (Health <= 0) { return; }

        Health -= newDamage;
        Debug.Log("TryDamage: " + newDamage + " de daño, vida restante: " + Health);

        if (Health <= 0)
        {
            Die();
        }
    }
}
