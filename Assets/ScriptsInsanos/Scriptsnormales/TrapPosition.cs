using UnityEngine;

public class TrapPosition : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject trapPrefab;
    [SerializeField] private int cost = 5;
    [SerializeField] private GameObject marker;

    private bool built = false;

    public void Interact()
    {
        if (built == true) { Debug.Log("Aquí ya hay una trampa"); return; }

        Inventory inventory = FindFirstObjectByType<Inventory>();

        if (inventory == null || inventory.SpendResources(cost) == false)
        {
            Debug.Log("Te faltan materiales. Necesitas " + cost);
            return;
        }

        Instantiate(trapPrefab, transform.position, Quaternion.identity);
        built = true;

        if (marker != null)
        {
            marker.SetActive(false);
        }

        Debug.Log("¡Construiste una trampa!");
    }
}
