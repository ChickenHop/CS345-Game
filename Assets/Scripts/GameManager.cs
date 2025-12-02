using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = System.Random;

public class GameManager : MonoBehaviour
{
    public bool fristWeapon = true;
    public float expForLevelUp = 10f;
    public int currentLevel = 1;
    public float currentEXP = 0;
    public float increaseExpForLevelUp = .10f;
    public static GameManager instance;
    [SerializeField] private Image expBar;
    public bool isPaused = false;
    public WeaponUIScript weaponUIScript;
    public List<GameObject> weaponPool= new List<GameObject>();
    public AudioClip clip;
    public List<GameObject> currentWeapons = new List<GameObject>();
    public GameObject inventoryUI;
    public GameObject winScreen;
    public GameObject loseScreen;
    public GameObject Statement;
    public GameObject Timer;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void addToCurrentWeapons(GameObject obj)
    {
         currentWeapons.Add(obj);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateExpBar();

        Invoke("StarterWeaponSelection", 0.1f);
    }
    private void StarterWeaponSelection()
    {
        Pause();
        ShowStarterChoices();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [ContextMenu("Pause")]
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0;
        Timer.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
    }
    [ContextMenu("Resume")]
    public void Resume(){
        isPaused = false;
        Time.timeScale = 1;
        Timer.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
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
        Pause();
        AudioManager.instance.PlaySound(clip, 1);
        currentLevel++;
        float overflow = currentEXP - expForLevelUp;
        expForLevelUp = (float)Math.Ceiling(expForLevelUp * (1 + increaseExpForLevelUp));
        currentEXP = (float)Math.Floor( overflow);
        expBar.fillAmount = currentEXP/ expForLevelUp;
        ShowWeaponChoices();
        PlayerEntity.Instance.HealPercent(0.10f);

    }

    public void ShowWeaponChoices()
    {
        weaponUIScript.gameObject.SetActive(true);

        List<GameObject> choices = new List<GameObject>();
        List<GameObject> ownedWeapons = new List<GameObject>(currentWeapons);

        while (choices.Count < 3)
        {
            // 50% chance to offer upgrade for a weapon you already have
            if (ownedWeapons.Count > 0 && UnityEngine.Random.value < 0.5f)
            {
                int index = UnityEngine.Random.Range(0, ownedWeapons.Count);
                GameObject upgradeWeapon = ownedWeapons[index];

                if (!choices.Contains(upgradeWeapon))
                {
                    choices.Add(upgradeWeapon);
                    continue;
                }
            }

            // pick new weapon
            if (weaponPool.Count == 0)
                break;

            int rand = UnityEngine.Random.Range(0, weaponPool.Count);
            GameObject randomWeapon = weaponPool[rand];
            weaponPool.RemoveAt(rand);

            if (!choices.Contains(randomWeapon))
                choices.Add(randomWeapon);
        }

        // In case weaponPool is small
        while (choices.Count < 3)
        {
            choices.Add(weaponPool[UnityEngine.Random.Range(0, weaponPool.Count)]);
        }

        // Assign chosen weapons to the UI
        weaponUIScript.setChooseables(choices[0], choices[1], choices[2]);

        // Get their components
        var wc0 = choices[0].GetComponent<WeaponsController>();
        var wc1 = choices[1].GetComponent<WeaponsController>();
        var wc2 = choices[2].GetComponent<WeaponsController>();

        // Set images
        weaponUIScript.setImages(wc0.icon, wc1.icon, wc2.icon);

        // Set descriptions
        weaponUIScript.descriptions[0].text = wc0.description;
        weaponUIScript.descriptions[1].text = wc1.description;
        weaponUIScript.descriptions[2].text = wc2.description;

        // Set names
        weaponUIScript.names[0].text = wc0.name;
        weaponUIScript.names[1].text = wc1.name;
        weaponUIScript.names[2].text = wc2.name;
    }

    public void ShowStarterChoices()
    {
        Random random = new Random();
        HashSet<int> uniqueNumbers = new HashSet<int>();
        int count = 3;
        int min = 0;
        

        while (uniqueNumbers.Count < count)
        {
            int randomNumber = random.Next(min, weaponPool.Count);
            uniqueNumbers.Add(randomNumber); // Add returns true if the element was added (i.e., it's unique)
        }
        List<int> nums = new List<int>();
        foreach (int uniqueNumber in uniqueNumbers)
        {
            nums.Add(uniqueNumber);
        }
  
        weaponUIScript.gameObject.SetActive(true);
        weaponUIScript.setChooseables(weaponPool[nums[0]], weaponPool[nums[1]], weaponPool[nums[2]]);
        var wc0 = weaponPool[nums[0]].GetComponent<WeaponsController>();
        var wc1 = weaponPool[nums[1]].GetComponent<WeaponsController>();
        var wc2 = weaponPool[nums[2]].GetComponent<WeaponsController>();

        // Set images
        weaponUIScript.setImages(wc0.icon, wc1.icon, wc2.icon);

        // Set descriptions
        weaponUIScript.descriptions[0].text = wc0.description;
        weaponUIScript.descriptions[1].text = wc1.description;
        weaponUIScript.descriptions[2].text = wc2.description;

        // Set names
        weaponUIScript.names[0].text = wc0.name;
        weaponUIScript.names[1].text = wc1.name;
        weaponUIScript.names[2].text = wc2.name;
    }

    public void Win()
    {
        winScreen.SetActive(true);
        Pause();
        Timer.SetActive(false);
        inventoryUI.gameObject.SetActive(false);
    }

    public void Lose()
    {
        loseScreen.SetActive(true);
        Pause();
        Timer.SetActive(false);
        inventoryUI.gameObject.SetActive(false);
    }


    public void UpdateExpBar()
    {
        expBar.fillAmount = currentEXP / expForLevelUp;
    }

    private void ChooseStarter()
    {
        weaponUIScript.enabled = true;
    }
    

    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Resume();
    }
}
