using System;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject[] currentWeapons;
    public Image[] weaponImages;
    public float expForLevelUp = 10f;
    public int currentLevel = 1;
    public float currentEXP = 0;
    public float increaseExpForLevelUp = .10f;
    public static GameManager instance;
    [SerializeField] private Image expBar;
    public bool isPaused = false;
    public WeaponUIScript weaponUIScript;
    [SerializeField] private GameObject[] weaponPool;
    private AudioSource audioSource;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateExpBar();
        audioSource = GetComponent<AudioSource>();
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
        Cursor.lockState = CursorLockMode.None;
    }
    [ContextMenu("Resume")]
    public void Resume(){
        isPaused = false;
        Time.timeScale = 1;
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
        audioSource.Play();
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
}
