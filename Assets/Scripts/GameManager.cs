using System;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] currentWeapons;
    public Image[] weaponImages;
    public float expForLevelUp = 10f;
    public int currentLevel = 1;
    public float currentEXP = 0;
    public float increaseExpForLevelUp = .10f;

    [SerializeField] private Image expBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateExpBar();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void addExp(float amount)
    {
        currentEXP += amount;
        if (currentEXP >= expForLevelUp)
        {
            LevelUp();
        }
        UpdateExpBar();
    }

    [ContextMenu("Level Up")]
    public void plusExp()
    {
        addExp(5);
    }

    private void LevelUp()
    {
        currentLevel++;
        float overflow = currentEXP - expForLevelUp;
        expForLevelUp = (float)Math.Ceiling(expForLevelUp * (1 + increaseExpForLevelUp));
        currentEXP = (float)Math.Floor( overflow);
        expBar.fillAmount = currentEXP/ expForLevelUp;
    }
    

    public void UpdateExpBar()
    {
        expBar.fillAmount = currentEXP / expForLevelUp;
    }
}
