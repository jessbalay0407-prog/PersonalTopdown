using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Text label;
    [SerializeField] private Image background;
    [SerializeField] private Color normalColor = new Color(0.22f, 0.2f, 0.26f, 0.95f);
    [SerializeField] private Color equippedColor = new Color(0.25f, 0.5f, 0.3f, 0.95f);

    private Inventory inventory;
    private int index;

    public void Setup(Inventory newInventory, int newIndex)
    {
        inventory = newInventory;
        index = newIndex;

        ItemSO item = inventory.Items[index];
        bool equipped = inventory.IsEquipped(index);
        string itemType = item.type == ItemType.Weapon ? "Arma" : "Equipamiento";

        label.text = item.itemName + "   (" + itemType + ")" + (equipped ? "   EQUIPADO" : "");
        background.color = equipped ? equippedColor : normalColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            inventory.Equip(index);
        }
    }
}
