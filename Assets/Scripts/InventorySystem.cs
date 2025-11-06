using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    [SerializeField] private Transform uiPanel;   // parent for UI item slots
    [SerializeField] private GameObject slotPrefab; // prefab for UI slot
    private Dictionary<string, int> items = new Dictionary<string, int>();

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void AddItem(StatBoostItem item)
    {
        if (items.ContainsKey(item.itemName))
        {
            items[item.itemName]++;
        }
        else
        {
            items[item.itemName] = 1;
            CreateUISlot(item);
        }

        UpdateUI(item);
    }

    private void CreateUISlot(StatBoostItem item)
    {
        GameObject slot = Instantiate(slotPrefab, uiPanel);
        slot.name = item.itemName;
        slot.transform.Find("Icon").GetComponent<Image>().sprite = item.icon;
        slot.transform.Find("Count").GetComponent<Text>().text = "1";
    }

    private void UpdateUI(StatBoostItem item)
    {
        Transform slot = uiPanel.Find(item.itemName);
        if (slot != null)
        {
            slot.transform.Find("Count").GetComponent<Text>().text = items[item.itemName].ToString();
        }
    }
}
