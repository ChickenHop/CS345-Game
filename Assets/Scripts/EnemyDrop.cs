using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [SerializeField] private GameObject[] possibleDrops; // prefabs of item pickups
    [SerializeField] private float dropChance = 0.3f;    // 30% chance

    public void TryDropItem()
    {
        if (Random.value <= dropChance)
        {
            int index = Random.Range(0, possibleDrops.Length);
            Instantiate(possibleDrops[index], transform.position, Quaternion.identity);
        }
    }
}
