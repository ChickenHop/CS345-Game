using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Items/StatBoostItem")]
public class StatBoostItem : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public float speedMultiplier = 1f;
    public float healthMultiplier = 1f;

    public void ApplyEffect(PlayerEntity player)
    {
        Debug.Log($"Picked up {itemName}");
        if (speedMultiplier > 1f)
            player.moveSpeed *= speedMultiplier;
            Debug.Log($"Speed increased: new speed = {player.moveSpeed}");
        if (healthMultiplier > 1f)
        {
            player.IncreaseMaxHealth(healthMultiplier);
        }

    }
}
