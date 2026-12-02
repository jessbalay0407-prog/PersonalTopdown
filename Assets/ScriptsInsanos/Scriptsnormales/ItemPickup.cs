using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemSO item;
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private float pickupDelay = 0.5f;

    private float spawnTime;

    private void Start()
    {
        spawnTime = Time.time;
    }

    public void SetItem(ItemSO newItem)
    {
        item = newItem;
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerStay(Collider other)
    {
        if (Time.time - spawnTime < pickupDelay) { return; }

        if (item != null && other.TryGetComponent<Inventory>(out Inventory inventory))
        {
            inventory.AddItem(item);
            Destroy(gameObject);
        }
    }
}
