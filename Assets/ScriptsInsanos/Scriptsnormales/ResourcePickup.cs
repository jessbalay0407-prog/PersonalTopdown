using UnityEngine;

public class ResourcePickup : MonoBehaviour
{
    [SerializeField] private int amount = 5;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Inventory>(out Inventory inventory))
        {
            inventory.AddResources(amount);
            Destroy(gameObject);
        }
    }
}