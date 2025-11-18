using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUIScript : MonoBehaviour
{
    public Image[] images;
    public Text[] texts;
    public Button[] buttons;

    public GameObject[] chooseableWeapons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }
    

    public void setChooseables(GameObject[] chooseableWeapons)
    {
        this.chooseableWeapons = chooseableWeapons;
    }
    
    public void setImages(Sprite sprite1, Sprite sprite2, Sprite sprite3)
    {
        images[0].sprite = sprite1;
        images[1].sprite = sprite2;
        images[2].sprite = sprite3;
    }

    public void setTexts(Text text1, Text text2, Text text3)
    {
        texts[0].text = text1.text;
        texts[1].text = text2.text;
        texts[2].text = text3.text;
    }
}
