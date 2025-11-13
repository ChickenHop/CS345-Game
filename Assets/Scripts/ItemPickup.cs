using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public StatBoostItem itemData;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerEntity player = other.GetComponent<PlayerEntity>();
            if (player != null)
            {
                itemData.ApplyEffect(player);
                Destroy(gameObject);
                InventorySystem.Instance.AddItem(itemData);

            }
        }
    }
}
