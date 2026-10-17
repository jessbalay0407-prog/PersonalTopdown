using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Inventario")]
    [SerializeField] private List<ItemSO> items = new List<ItemSO>();

    [Header("Recursos")]
    [SerializeField] private int resources;

    private int currentWeaponIndex = -1;

    public ItemSO CurrentWeapon { get; private set; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CycleWeapon();
        }
    }

    public void AddItem(ItemSO item)
    {
        items.Add(item);
        Debug.Log("Obtuviste: " + item.itemName);

        if (item.type == ItemType.Weapon && CurrentWeapon == null)
        {
            currentWeaponIndex = items.Count - 1;
            CurrentWeapon = item;
            Debug.Log("Arma actual: " + CurrentWeapon.itemName);
        }
    }

    public void AddResources(int amount)
    {
        resources += amount;
        Debug.Log("Recursos: " + resources);
    }

    private void CycleWeapon()
    {
        for (int i = 1; i <= items.Count; i++)
        {
            int index = (currentWeaponIndex + i) % items.Count;

            if (items[index].type == ItemType.Weapon)
            {
                currentWeaponIndex = index;
                CurrentWeapon = items[index];
                Debug.Log("Arma actual: " + CurrentWeapon.itemName);
                return;
            }
        }
    }
}