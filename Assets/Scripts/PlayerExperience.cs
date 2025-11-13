using UnityEngine;
using UnityEngine.UI;

public class PlayerExperience : MonoBehaviour
{
    public static PlayerExperience Instance;

    [Header("UI References")]
    [SerializeField] private Image expFillImage; // Your fill bar image

    [Header("XP Settings")]
    [SerializeField] private int level = 1;
    [SerializeField] private float currentXP = 0f;
    [SerializeField] private float xpToNextLevel = 100f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void AddExperience(float amount)
    {
        currentXP += amount;

        // Check for level-up
        if (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            level++;
            xpToNextLevel *= 1.25f; // increase required XP per level
            Debug.Log($"Level up! New level: {level}");
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        float fill = currentXP / xpToNextLevel;
        expFillImage.fillAmount = Mathf.Clamp01(fill);

    }
}
