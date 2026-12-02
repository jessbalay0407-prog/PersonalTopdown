using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private float timeBetweenHits = 0.5f;
    [SerializeField] private Vector3 size = new Vector3(2f, 1.5f, 2f);
    [SerializeField] private LayerMask attackerLayer = 1 << 6;

    private float timer;

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0) { return; }
        timer = timeBetweenHits;

        Collider[] hits = Physics.OverlapBox(transform.position + Vector3.up * size.y / 2f, size / 2f);

        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

        foreach (Collider hit in hits)
        {
            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            if (damageable == null || alreadyHit.Contains(damageable)) { continue; }
            alreadyHit.Add(damageable);

            string targetName = ((Component)damageable).name;

            if ((damageable.hitBy.value & attackerLayer.value) == 0)
            {
                if (hit.GetComponentInParent<PlayerController>() != null)
                {
                    Debug.Log("La trampa NO te hace daño a ti (" + targetName + ")");
                }
                continue;
            }

            Debug.Log("¡La trampa le pegó a " + targetName + "!");
            damageable.TryDamage(damage, attackerLayer);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.up * size.y / 2f, size);
    }
}
