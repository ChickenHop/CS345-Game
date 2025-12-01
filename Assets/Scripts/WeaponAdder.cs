using UnityEngine;

public class WeaponAdder : MonoBehaviour
{
    public GameObject weapon;
    private InventoryUI inventoryUI;
    public GameObject statement;

    public GameObject chooser;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryUI = GameObject.Find("Inventory").GetComponent<InventoryUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectWeapon()
    {
        if (GameManager.instance.currentWeapons.Contains(weapon))
        {
            UpgradeWeapon(weapon);
        }
        else
        {
            GameObject newWeap = Instantiate(weapon);
            GameManager.instance.addToCurrentWeapons(newWeap);
        }

        GameManager.instance.weaponUIScript.gameObject.SetActive(false);
        GameManager.instance.Resume();
    }

    private void UpgradeWeapon(GameObject weaponObj)
    {
        WeaponsController wc = weaponObj.GetComponent<WeaponsController>();

        wc.damage += 2;
        wc.pierce += 1;
        wc.amount += 1;
        wc.cooldownDuration *= 0.90f; 
    }
    public void setWeapon(GameObject obj)
    {
        weapon = obj;
        Debug.Log("Name " + obj.name);
    }
    
    [ContextMenu("Add")]
    public void addWeaponToInventory()
    {
        weapon.SetActive(true);
        Sprite sprite = weapon.GetComponent<SpriteRenderer>().sprite;
        inventoryUI.setWeaponImage(sprite);
        if (GameManager.instance.weaponPool.Contains(weapon))
        {
            GameManager.instance.weaponPool.Remove(weapon);
            GameManager.instance.currentWeapons.Add(weapon);
        }
        GameManager.instance.Resume();
        chooser.SetActive(false);
        statement.SetActive(false);
        
    }
}
