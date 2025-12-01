using UnityEngine;

public class WeaponAdder : MonoBehaviour
{
    public GameObject weapon;
    private InventoryUI inventoryUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryUI = GameObject.Find("Inventory").GetComponent<InventoryUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setWeapon(GameObject obj)
    {
        weapon = obj;
    }
    
    [ContextMenu("Add")]
    public void addWeaponToInventory()
    {
        weapon.SetActive(true);
        Sprite sprite = weapon.GetComponent<SpriteRenderer>().sprite;
        inventoryUI.setWeaponImage(sprite);
    }
}
