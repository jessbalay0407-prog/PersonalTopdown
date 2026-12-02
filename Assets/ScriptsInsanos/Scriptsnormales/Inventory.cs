using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Inventario")]
    [SerializeField] private List<ItemSO> items = new List<ItemSO>();

    [Header("Recursos")]
    [SerializeField] private int resources;

    private int currentWeaponIndex = -1;
    private int currentEquipmentIndex = -1;

    public ItemSO CurrentWeapon { get; private set; }
    public ItemSO CurrentEquipment { get; private set; }

    public List<ItemSO> Items => items;

    public event System.Action Changed;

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

        Changed?.Invoke();
    }

    public bool IsEquipped(int index)
    {
        return index == currentWeaponIndex || index == currentEquipmentIndex;
    }

    public void Equip(int index)
    {
        if (index < 0 || index >= items.Count) { return; }

        ItemSO item = items[index];

        if (IsEquipped(index))
        {
            Debug.Log(item.itemName + " ya está equipado");
            return;
        }

        if (item.type == ItemType.Weapon)
        {
            if (CurrentWeapon != null)
            {
                Debug.Log("Desequipaste: " + CurrentWeapon.itemName);
            }

            currentWeaponIndex = index;
            CurrentWeapon = item;
        }
        else
        {
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();

            if (CurrentEquipment != null)
            {
                Debug.Log("Desequipaste: " + CurrentEquipment.itemName);
                if (playerHealth != null) { playerHealth.Health -= CurrentEquipment.extraLife; }
            }

            currentEquipmentIndex = index;
            CurrentEquipment = item;
            if (playerHealth != null) { playerHealth.Health += item.extraLife; }
        }

        Debug.Log("Equipaste: " + item.itemName);
        Changed?.Invoke();
    }

    public void AddResources(int amount)
    {
        resources += amount;
        Debug.Log("Recursos: " + resources);
    }

    public int Resources => resources;

    public bool SpendResources(int amount)
    {
        if (resources < amount)
        {
            return false;
        }

        resources -= amount;
        Debug.Log("Gastaste " + amount + " materiales. Te quedan: " + resources);
        return true;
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
                Changed?.Invoke();
                return;
            }
        }
    }
}