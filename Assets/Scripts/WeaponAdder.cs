using System.Linq;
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

    
    public void setWeapon(GameObject obj)
    {
        weapon = obj;
        Debug.Log("Name " + obj.name);
    }

    void OnDisable()
    {
        weapon = null;
    }
    
    [ContextMenu("Add")]
    public void addWeaponToInventory()
    {   
        WeaponsController wc = weapon.GetComponent<WeaponsController>();
        weapon.SetActive(true);
        Sprite sprite = weapon.GetComponent<SpriteRenderer>().sprite;
        inventoryUI.setWeaponImage(wc.icon);
        if (GameManager.instance.weaponPool.Contains(weapon))
        {   
            GameManager.instance.currentWeapons.Add(weapon);
            GameManager.instance.weaponPool.Remove(weapon);
            wc.WeaponLevel++;
            weapon.SetActive(true);
        }
        else if (GameManager.instance.currentWeapons.Contains(weapon))
        {
            wc.LevelUpWeapon();
        }

        if (GameManager.instance.fristWeapon)
        {
            wc.BecomeMajor();
        }
        GameManager.instance.Resume();
        chooser.SetActive(false);
        statement.SetActive(false);
        
    }
}
