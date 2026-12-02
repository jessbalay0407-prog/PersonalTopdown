using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlot slotPrefab;
    [SerializeField] private Inventory inventory;

    private void Start()
    {
        if (inventory == null)
        {
            inventory = FindFirstObjectByType<Inventory>();
        }

        if (inventory != null)
        {
            inventory.Changed += Refresh;
        }

        panel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.Changed -= Refresh;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            panel.SetActive(!panel.activeSelf);

            if (panel.activeSelf)
            {
                Refresh();
            }
        }
    }

    private void Refresh()
    {
        if (!panel.activeSelf || inventory == null) { return; }

        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < inventory.Items.Count; i++)
        {
            InventorySlot slot = Instantiate(slotPrefab, slotContainer);
            slot.Setup(inventory, i);
        }
    }
}
