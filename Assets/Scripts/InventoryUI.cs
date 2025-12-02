using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Image[] slots = new Image[4];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setWeaponImage(Sprite sprite)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].sprite.name == sprite.name)
            {
                break;
            }
            if (slots[i].sprite.name == "Blank")
            {
                slots[i].sprite = sprite;
                break;
            }
        }
    }
}
