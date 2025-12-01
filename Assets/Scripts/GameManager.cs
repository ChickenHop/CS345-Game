using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public List<GameObject> currentWeapons = new List<GameObject>(4);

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
    }
    

    public void UpdateExpBar()
    {
        expBar.fillAmount = currentEXP / expForLevelUp;
    }

    private void ChooseStarter()
    {
        weaponUIScript.enabled = true;
    }

    public void setWeaponsForChoice()
    {
        
    }
}
