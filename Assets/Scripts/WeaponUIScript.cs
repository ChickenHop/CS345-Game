using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUIScript : MonoBehaviour
{
    public Image[] images;
    public Text[] descriptions;
    public Text[] names;
    private InventoryUI inventoryUI;
    public WeaponAdder[] chooseableWeapons;
    
    void Awake()
    {
        // The 'true' parameter includes inactive children
        chooseableWeapons = GetComponentsInChildren<WeaponAdder>(true);
    
        Debug.Log($"Found {chooseableWeapons.Length} WeaponSlots (including inactive)");
    
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    

    public void setChooseables(GameObject chooseable1, GameObject chooseable2, GameObject chooseable3)
    {
        chooseableWeapons[0].setWeapon(chooseable1);
        chooseableWeapons[1].setWeapon(chooseable2);
        chooseableWeapons[2].setWeapon(chooseable3);
    }
    
    public void setImages(Sprite sprite1, Sprite sprite2, Sprite sprite3)
    {
        images[0].sprite = sprite1;
        images[1].sprite = sprite2;
        images[2].sprite = sprite3;
    }

    public void setdescriptions(Text text1, Text text2, Text text3)
    {
        descriptions[0].text = text1.text; 
        descriptions[1].text = text2.text;
        descriptions[2].text = text3.text;
    }

    public void setNames(Text text1, Text text2, Text text3)
    {
        names[0].text = text1.text;
        names[1].text = text2.text;
        names[2].text = text3.text;
    }
}
